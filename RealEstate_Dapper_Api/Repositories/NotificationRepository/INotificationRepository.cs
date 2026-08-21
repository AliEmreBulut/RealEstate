using System.Data;
using RealEstate_Dapper_Api.Dtos.NotificationDtos;

namespace RealEstate_Dapper_Api.Repositories.NotificationRepository;

public interface INotificationRepository
{
    Task<NotificationPagedResultDto> GetUserNotificationsAsync(int userId, int page, int pageSize);
    Task<int> GetUnreadCountAsync(int userId);
    Task<bool> MarkAsReadAsync(long notificationId, int userId);
    Task<int> MarkAllAsReadAsync(int userId);
    Task<int> CleanupExpiredNotificationsAsync(int readRetentionDays, int unreadRetentionDays, int batchSize, CancellationToken cancellationToken);

    Task InsertNotificationAsync(IDbConnection connection, IDbTransaction transaction, NotificationInsertModel model);
    Task InsertAdminNotificationsForPropertyRequestCreatedAsync(IDbConnection connection, IDbTransaction transaction, int propertyRequestId, string title);
    Task InsertAdminNotificationsForPropertyRequestReadyForApprovalAsync(IDbConnection connection, IDbTransaction transaction, int propertyRequestId, string title);
    Task InsertFavoriteNotificationsForPriceDropAsync(IDbConnection connection, IDbTransaction transaction, int productId, string title, decimal oldPrice, decimal newPrice);
}
