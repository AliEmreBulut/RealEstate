using System.Data;
using System.Globalization;
using Dapper;
using Microsoft.Data.SqlClient;
using RealEstate_Dapper_Api.Dtos.NotificationDtos;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.NotificationRepository;

public sealed class NotificationRepository : INotificationRepository
{
    private readonly Context _context;

    public NotificationRepository(Context context)
    {
        _context = context;
    }

    public async Task<NotificationPagedResultDto> GetUserNotificationsAsync(int userId, int page, int pageSize)
    {
        var sanitizedPage = Math.Max(1, page);
        var sanitizedPageSize = Math.Clamp(pageSize, 1, 50);
        var offset = (sanitizedPage - 1) * sanitizedPageSize;

        const string sql = """
            SELECT COUNT(1) FROM Notification WHERE RecipientUserId = @userId;
            SELECT COUNT(1) FROM Notification WHERE RecipientUserId = @userId AND IsRead = 0;
            SELECT NotificationId, RecipientUserId, Type, Title, Message, EntityType, EntityId,
                   ActionUrl, IsRead, ReadAt, CreatedAt, PayloadJson
            FROM Notification
            WHERE RecipientUserId = @userId
            ORDER BY CreatedAt DESC, NotificationId DESC
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            """;

        using var connection = _context.CreateConnection();
        using var multi = await connection.QueryMultipleAsync(sql, new
        {
            userId,
            offset,
            pageSize = sanitizedPageSize
        });

        var totalCount = await multi.ReadSingleAsync<int>();
        var unreadCount = await multi.ReadSingleAsync<int>();
        var items = (await multi.ReadAsync<ResultNotificationDto>()).ToList();

        return new NotificationPagedResultDto
        {
            Items = items,
            TotalCount = totalCount,
            UnreadCount = unreadCount,
            Page = sanitizedPage,
            PageSize = sanitizedPageSize
        };
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        const string sql = "SELECT COUNT(1) FROM Notification WHERE RecipientUserId = @userId AND IsRead = 0;";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, new { userId });
    }

    public async Task<bool> MarkAsReadAsync(long notificationId, int userId)
    {
        const string sql = """
            UPDATE Notification
            SET IsRead = 1, ReadAt = COALESCE(ReadAt, SYSUTCDATETIME())
            WHERE NotificationId = @notificationId AND RecipientUserId = @userId;
            """;
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { notificationId, userId });
        return affected > 0;
    }

    public async Task<int> MarkAllAsReadAsync(int userId)
    {
        const string sql = """
            UPDATE Notification
            SET IsRead = 1, ReadAt = SYSUTCDATETIME()
            WHERE RecipientUserId = @userId AND IsRead = 0;
            """;
        using var connection = _context.CreateConnection();
        return await connection.ExecuteAsync(sql, new { userId });
    }

    public async Task<int> CleanupExpiredNotificationsAsync(
        int readRetentionDays,
        int unreadRetentionDays,
        int batchSize,
        CancellationToken cancellationToken)
    {
        var readCutoff = DateTime.UtcNow.AddDays(-Math.Max(1, readRetentionDays));
        var unreadCutoff = DateTime.UtcNow.AddDays(-Math.Max(1, unreadRetentionDays));
        var sanitizedBatchSize = Math.Clamp(batchSize, 10, 5000);

        const string deleteBatchSql = """
            DELETE TOP (@batchSize)
            FROM Notification
            WHERE (IsRead = 1 AND (ReadAt < @readCutoff OR (ReadAt IS NULL AND CreatedAt < @readCutoff)))
               OR (IsRead = 0 AND CreatedAt < @unreadCutoff);
            """;

        var totalDeleted = 0;
        using var connection = _context.CreateConnection();

        while (!cancellationToken.IsCancellationRequested)
        {
            var deleted = await connection.ExecuteAsync(deleteBatchSql, new
            {
                batchSize = sanitizedBatchSize,
                readCutoff,
                unreadCutoff
            });

            totalDeleted += deleted;
            if (deleted < sanitizedBatchSize)
                break;

            await Task.Delay(25, cancellationToken);
        }

        return totalDeleted;
    }

    public async Task InsertNotificationAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        NotificationInsertModel model)
    {
        const string sql = """
            INSERT INTO Notification
                (RecipientUserId, Type, Title, Message, EntityType, EntityId, ActionUrl,
                 IsRead, CreatedAt, DeduplicationKey, PayloadJson)
            SELECT
                @RecipientUserId, @Type, @Title, @Message, @EntityType, @EntityId, @ActionUrl,
                0, SYSUTCDATETIME(), @DeduplicationKey, @PayloadJson
            WHERE NOT EXISTS (
                SELECT 1 FROM Notification WITH (UPDLOCK, HOLDLOCK)
                WHERE DeduplicationKey = @DeduplicationKey
            );
            """;

        try
        {
            await connection.ExecuteAsync(sql, model, transaction);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            // Idempotent duplicate key guard
        }
    }

    public async Task InsertAdminNotificationsForPropertyRequestCreatedAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        int propertyRequestId,
        string title)
    {
        const string sql = """
            INSERT INTO Notification
                (RecipientUserId, Type, Title, Message, EntityType, EntityId, ActionUrl,
                 IsRead, CreatedAt, DeduplicationKey)
            SELECT
                u.UserId,
                @type,
                @titleText,
                @message,
                'PropertyRequest',
                @propertyRequestId,
                '/AdminPropertyRequest/Index',
                0,
                SYSUTCDATETIME(),
                CONCAT('request_created:', @propertyRequestId, ':', u.UserId)
            FROM AppUser u WITH (UPDLOCK, HOLDLOCK)
            WHERE u.RoleType = 1 AND u.IsActive = 1
              AND NOT EXISTS (
                  SELECT 1 FROM Notification n WITH (UPDLOCK, HOLDLOCK)
                  WHERE n.DeduplicationKey = CONCAT('request_created:', @propertyRequestId, ':', u.UserId)
              );
            """;

        var safeTitle = string.IsNullOrWhiteSpace(title) ? "Yeni İlan Talebi" : title.Trim();
        var message = $"\"{safeTitle}\" başlıklı yeni bir ilan talebi oluşturuldu.";

        try
        {
            await connection.ExecuteAsync(sql, new
            {
                type = NotificationType.PropertyRequestCreated,
                titleText = "Yeni İlan Talebi",
                message,
                propertyRequestId
            }, transaction);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            // Idempotent duplicate key guard
        }
    }

    public async Task InsertAdminNotificationsForPropertyRequestReadyForApprovalAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        int propertyRequestId,
        string title)
    {
        const string sql = """
            INSERT INTO Notification
                (RecipientUserId, Type, Title, Message, EntityType, EntityId, ActionUrl,
                 IsRead, CreatedAt, DeduplicationKey)
            SELECT
                u.UserId,
                @type,
                @titleText,
                @message,
                'PropertyRequest',
                @propertyRequestId,
                '/AdminPropertyRequest/Index',
                0,
                SYSUTCDATETIME(),
                CONCAT('request_ready:', @propertyRequestId, ':', u.UserId)
            FROM AppUser u WITH (UPDLOCK, HOLDLOCK)
            WHERE u.RoleType = 1 AND u.IsActive = 1
              AND NOT EXISTS (
                  SELECT 1 FROM Notification n WITH (UPDLOCK, HOLDLOCK)
                  WHERE n.DeduplicationKey = CONCAT('request_ready:', @propertyRequestId, ':', u.UserId)
              );
            """;

        var safeTitle = string.IsNullOrWhiteSpace(title) ? "İlan Talebi" : title.Trim();
        var message = $"\"{safeTitle}\" başlıklı ilan talebi danışman tarafından onaya gönderildi.";

        try
        {
            await connection.ExecuteAsync(sql, new
            {
                type = NotificationType.PropertyRequestReadyForApproval,
                titleText = "Onay Bekleyen İlan Talebi",
                message,
                propertyRequestId
            }, transaction);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            // Idempotent duplicate key guard
        }
    }

    public async Task InsertFavoriteNotificationsForPriceDropAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        int productId,
        string title,
        decimal oldPrice,
        decimal newPrice)
    {
        const string sql = """
            INSERT INTO Notification
                (RecipientUserId, Type, Title, Message, EntityType, EntityId, ActionUrl,
                 IsRead, CreatedAt, DeduplicationKey)
            SELECT
                f.AppUserId,
                @type,
                @titleText,
                @message,
                'Product',
                @productId,
                CONCAT('/Property/Index/', @productId),
                0,
                SYSUTCDATETIME(),
                CONCAT('price_drop:', @productId, ':', @newPriceStr, ':', f.AppUserId)
            FROM Favorites f
            INNER JOIN AppUser u WITH (UPDLOCK, HOLDLOCK) ON u.UserId = f.AppUserId
            WHERE f.ProductId = @productId AND u.IsActive = 1
              AND NOT EXISTS (
                  SELECT 1 FROM Notification n WITH (UPDLOCK, HOLDLOCK)
                  WHERE n.DeduplicationKey = CONCAT('price_drop:', @productId, ':', @newPriceStr, ':', f.AppUserId)
              );
            """;

        var safeTitle = string.IsNullOrWhiteSpace(title) ? "İlan" : title.Trim();
        var trCulture = new CultureInfo("tr-TR");
        var message = $"Favorinizdeki \"{safeTitle}\" ilanının fiyatı {oldPrice.ToString("N0", trCulture)} ₺ yerine {newPrice.ToString("N0", trCulture)} ₺ olarak güncellendi.";
        var newPriceStr = newPrice.ToString("0.##", CultureInfo.InvariantCulture);

        try
        {
            await connection.ExecuteAsync(sql, new
            {
                type = NotificationType.ProductPriceDropped,
                titleText = "Fiyat Düştü!",
                message,
                productId,
                newPriceStr
            }, transaction);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            // Idempotent duplicate key guard
        }
    }
}
