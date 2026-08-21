using Dapper;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_Api.Dtos.NotificationDtos;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Repositories.NotificationRepository;
using Microsoft.Data.SqlClient;
using System.Data;

namespace RealEstate_Dapper_Api.Repositories.PropertyRequestRepository
{
    public class PropertyRequestRepository : IPropertyRequestRepository
    {
        private readonly Context _context;
        private readonly INotificationRepository _notificationRepository;

        public PropertyRequestRepository(Context context, INotificationRepository notificationRepository)
        {
            _context = context;
            _notificationRepository = notificationRepository;
        }

        public async Task<bool> CreatePropertyRequestAsync(CreatePropertyRequestDto createPropertyRequestDto)
        {
            const string query = """
                INSERT INTO PropertyRequest
                    (NameSurname, Email, PhoneNumber, Title, Description, Price, City, District,
                     CategoryID, Status, RequestDate, AppUserId, LastStatusAt, SubmissionKey)
                VALUES
                    (@nameSurname, @email, @phoneNumber, @title, @description, @price, @city, @district,
                     @categoryID, 'Pending', GETDATE(), @appUserId, SYSUTCDATETIME(), @submissionKey);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """;
            var parameters = new DynamicParameters();
            parameters.Add("@nameSurname", createPropertyRequestDto.NameSurname);
            parameters.Add("@email", createPropertyRequestDto.Email);
            parameters.Add("@phoneNumber", createPropertyRequestDto.PhoneNumber);
            parameters.Add("@title", createPropertyRequestDto.Title);
            parameters.Add("@description", createPropertyRequestDto.Description);
            parameters.Add("@price", createPropertyRequestDto.Price);
            parameters.Add("@city", createPropertyRequestDto.City);
            parameters.Add("@district", createPropertyRequestDto.District);
            parameters.Add("@categoryID", createPropertyRequestDto.CategoryID);
            parameters.Add("@appUserId", createPropertyRequestDto.AppUserId);
            parameters.Add("@submissionKey", createPropertyRequestDto.SubmissionKey);

            using (var connection = _context.CreateConnection())
            {
                connection.Open();
                using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
                try
                {
                    var recentDuplicateExists = await connection.ExecuteScalarAsync<bool>(
                        """
                        SELECT CASE WHEN EXISTS (
                            SELECT 1
                            FROM PropertyRequest WITH (UPDLOCK, HOLDLOCK)
                            WHERE AppUserId=@appUserId
                              AND CategoryID=@categoryID
                              AND LTRIM(RTRIM(Title))=LTRIM(RTRIM(@title))
                              AND LTRIM(RTRIM(Description))=LTRIM(RTRIM(@description))
                              AND LTRIM(RTRIM(City))=LTRIM(RTRIM(@city))
                              AND LTRIM(RTRIM(District))=LTRIM(RTRIM(@district))
                              AND ((Price IS NULL AND @price IS NULL) OR Price=@price)
                              AND Status IN ('Pending', 'Reviewing')
                              AND RequestDate >= DATEADD(MINUTE, -10, GETDATE())
                        ) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END;
                        """,
                        parameters,
                        transaction,
                        commandTimeout: 60);

                    if (recentDuplicateExists)
                    {
                        transaction.Commit();
                        return false;
                    }

                    var requestId = await connection.QuerySingleAsync<int>(query, parameters, transaction, commandTimeout: 60);
                    await connection.ExecuteAsync(
                        """
                           INSERT INTO PropertyRequestStatusHistory
                           (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, CustomerMessage)
                           VALUES (@requestId, NULL, 'Pending', @userId, N'Talebiniz sisteme alındı.');
                           """,
                        new { requestId, userId = createPropertyRequestDto.AppUserId }, transaction, commandTimeout: 60);

                    await _notificationRepository.InsertAdminNotificationsForPropertyRequestCreatedAsync(
                        connection, transaction, requestId, createPropertyRequestDto.Title);

                    transaction.Commit();
                    return true;
                }
                catch (SqlException ex) when (ex.Number is 2601 or 2627)
                {
                    transaction.Rollback();

                    var existingRequestBelongsToUser = await connection.ExecuteScalarAsync<bool>(
                        """
                        SELECT CASE WHEN EXISTS (
                            SELECT 1 FROM PropertyRequest
                            WHERE SubmissionKey=@submissionKey AND AppUserId=@appUserId
                        ) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END;
                        """,
                        new
                        {
                            submissionKey = createPropertyRequestDto.SubmissionKey,
                            appUserId = createPropertyRequestDto.AppUserId
                        });

                    if (existingRequestBelongsToUser)
                        return false;

                    throw;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task DeletePropertyRequestAsync(int id)
        {
            string query = "DELETE FROM PropertyRequest WHERE PropertyRequestId = @id";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultPropertyRequestDto>> GetAllPropertyRequestAsync()
        {
            using (var connection = _context.CreateConnection())
            {
                return await GetRequestsAsync(connection, null, null);
            }
        }

        public async Task<GetPropertyRequestByIdDto?> GetPropertyRequestByIdAsync(int id)
        {
            string query = "SELECT PropertyRequestId, AppUserId, CategoryID FROM PropertyRequest WHERE PropertyRequestId = @id";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            using (var connection = _context.CreateConnection())
            {
                var value = await connection.QueryFirstOrDefaultAsync<GetPropertyRequestByIdDto>(query, parameters);
                return value;
            }
        }

        public async Task<List<ResultPropertyRequestDto>> GetPropertyRequestByUserIdAsync(int userId)
        {
            using (var connection = _context.CreateConnection())
            {
                return await GetRequestsAsync(connection, userId, null);
            }
        }

        public async Task<List<ResultPropertyRequestDto>> GetAssignedToAgentAsync(int agentId)
        {
            using var connection = _context.CreateConnection();
            return await GetRequestsAsync(connection, null, agentId);
        }

        public async Task AssignAsync(int id, AssignPropertyRequestDto dto, int adminId)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                var request = await connection.QuerySingleOrDefaultAsync<RequestAssignmentState>(
                    """
                       SELECT PropertyRequestId, AssignedAgentId, AppUserId, ConvertedProductId, Status, Title, Description,
                              Price, City, District, CategoryID
                       FROM PropertyRequest WITH (UPDLOCK, HOLDLOCK) WHERE PropertyRequestId = @id
                       """,
                    new { id }, transaction);
                if (request is null) throw new KeyNotFoundException("İlan talebi bulunamadı.");
                if (request.Status is "Rejected" or "Cancelled" or "Published")
                    throw new InvalidOperationException("Sonlandırılmış bir talep danışmana atanamaz.");

                var validAgent = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM AppUser WITH (UPDLOCK, HOLDLOCK) WHERE UserId=@agentId AND RoleType=@role AND IsActive=1",
                    new { agentId = dto.AgentId, role = (byte)RoleType.Agent }, transaction);
                if (validAgent == 0) throw new InvalidOperationException("Devralacak danışman aktif değil veya danışman yetkisine sahip değil.");

                var productId = request.ConvertedProductId;
                if (productId.HasValue)
                {
                    await connection.ExecuteAsync("UPDATE Product SET AppUserId=@agentId WHERE ProductID=@productId",
                        new { dto.AgentId, productId }, transaction);
                    if (request.AssignedAgentId != dto.AgentId)
                    {
                        await connection.ExecuteAsync(
                            """
                               INSERT INTO ProductAssignmentHistory
                               (ProductId, FromAppUserId, ToAppUserId, ChangedByUserId, ChangeType, BatchId)
                               VALUES (@productId, @fromId, @toId, @adminId, 'PropertyRequestReassignment', @batchId)
                               """,
                            new { productId, fromId = request.AssignedAgentId, toId = dto.AgentId, adminId, batchId = Guid.NewGuid() }, transaction);
                    }
                }
                else
                {
                    productId = await connection.QuerySingleAsync<int>(
                        """
                           INSERT INTO Product
                           (Title, Price, City, District, CoverImage, Description, Type, CategoryID,
                            AppUserId, InitialAgentId, Address, CreatedDate, IsApproved, PortfolioNo)
                           VALUES (@Title, @Price, @City, @District, '', @Description, N'Belirtilmedi', @CategoryID,
                                   @AgentId, @AgentId, CONCAT(@District, ', ', @City), GETDATE(), 0,
                                   CONCAT('T', RIGHT(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 8)));
                           SELECT CAST(SCOPE_IDENTITY() AS INT);
                           """,
                        new { request.Title, Price = request.Price ?? 0, request.City, request.District, request.Description, request.CategoryID, AgentId = dto.AgentId }, transaction);
                    await connection.ExecuteAsync("INSERT INTO ProductDetails (ProductID) VALUES (@productId)", new { productId }, transaction);
                }

                var isReassignment = request.AssignedAgentId != dto.AgentId;

                await connection.ExecuteAsync(
                    """
                       UPDATE PropertyRequest SET AssignedAgentId=@agentId, AssignedByUserId=@adminId,
                           AssignedAt=SYSUTCDATETIME(), ConvertedProductId=@productId,
                           Status='Assigned', LastStatusAt=SYSUTCDATETIME()
                       WHERE PropertyRequestId=@id;
                       INSERT INTO PropertyRequestStatusHistory
                           (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, InternalNote, CustomerMessage)
                       VALUES (@id, @oldStatus, 'Assigned', @adminId, @internalNote,
                               COALESCE(NULLIF(@customerMessage, ''), N'Talebinize bir danışman atandı.'));
                       """,
                    new
                    {
                        id,
                        agentId = dto.AgentId,
                        adminId,
                        productId,
                        oldStatus = request.Status,
                        internalNote = dto.InternalNote,
                        customerMessage = dto.CustomerMessage
                    }, transaction);

                if (isReassignment)
                {
                    // Atanan yeni danismana bildirim
                    await _notificationRepository.InsertNotificationAsync(connection, transaction, new NotificationInsertModel
                    {
                        RecipientUserId = dto.AgentId,
                        Type = NotificationType.PropertyRequestAssigned,
                        Title = "Yeni Talep Atandı",
                        Message = $"\"{request.Title}\" başlıklı ilan talebi size atandı.",
                        EntityType = "PropertyRequest",
                        EntityId = id,
                        ActionUrl = "/EstateAgent/AssignedRequests/Index",
                        DeduplicationKey = $"request_assigned_agent:{id}:{dto.AgentId}"
                    });

                    // Talep sahibine bildirim
                    if (request.AppUserId.HasValue)
                    {
                        await _notificationRepository.InsertNotificationAsync(connection, transaction, new NotificationInsertModel
                        {
                            RecipientUserId = request.AppUserId.Value,
                            Type = NotificationType.PropertyRequestAssigned,
                            Title = "Talebinize Danışman Atandı",
                            Message = $"\"{request.Title}\" başlıklı ilan talebiniz için danışman ataması yapıldı.",
                            EntityType = "PropertyRequest",
                            EntityId = id,
                            ActionUrl = "/Profile/Index#v-pills-requests",
                            DeduplicationKey = $"request_assigned_member:{id}:{dto.AgentId}"
                        });
                    }
                }

                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        public async Task UpdateProgressAsync(int id, UpdatePropertyRequestProgressDto dto, int actorId, bool isAdmin)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                var request = await connection.QuerySingleOrDefaultAsync<RequestProgressState>(
                    "SELECT Status, AssignedAgentId, AppUserId, Title FROM PropertyRequest WITH (UPDLOCK, HOLDLOCK) WHERE PropertyRequestId=@id",
                    new { id }, transaction);
                if (request is null) throw new KeyNotFoundException("İlan talebi bulunamadı.");
                if (!isAdmin && request.AssignedAgentId != actorId) throw new UnauthorizedAccessException("Bu talep size atanmamış.");
                if (request.Status is "Published" or "Rejected" or "Cancelled")
                    throw new InvalidOperationException("Sonlandırılmış bir talebin süreci güncellenemez.");
                if (!isAdmin && StatusRank(dto.Status) < StatusRank(request.Status))
                    throw new InvalidOperationException("Talep süreci önceki bir aşamaya geri alınamaz.");

                if (request.Status != dto.Status)
                {
                    await connection.ExecuteAsync(
                        """
                           UPDATE PropertyRequest SET Status=@status, LastStatusAt=SYSUTCDATETIME() WHERE PropertyRequestId=@id;
                           INSERT INTO PropertyRequestStatusHistory
                               (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, CustomerMessage)
                           VALUES (@id, @oldStatus, @status, @actorId, @customerMessage);
                           """,
                        new
                        {
                            id,
                            status = dto.Status,
                            oldStatus = request.Status,
                            actorId,
                            customerMessage = dto.CustomerMessage
                        }, transaction);

                    if (request.AppUserId.HasValue)
                    {
                        var safeMessage = !string.IsNullOrWhiteSpace(dto.CustomerMessage)
                            ? dto.CustomerMessage.Trim()
                            : GetSafeStatusMessage(request.Title, dto.Status);

                        await _notificationRepository.InsertNotificationAsync(connection, transaction, new NotificationInsertModel
                        {
                            RecipientUserId = request.AppUserId.Value,
                            Type = NotificationType.PropertyRequestStatusChanged,
                            Title = "Talep Durumu Güncellendi",
                            Message = safeMessage,
                            EntityType = "PropertyRequest",
                            EntityId = id,
                            ActionUrl = "/Profile/Index#v-pills-requests",
                            DeduplicationKey = $"request_status:{id}:{dto.Status}"
                        });
                    }
                }

                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        public async Task SubmitForApprovalAsync(int id, int agentId)
        {
            const string customerMessage = "İlanınız danışman tarafından hazırlandı ve yönetici onayına gönderildi.";
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                var request = await connection.QuerySingleOrDefaultAsync<RequestProgressState>(
                    """
                    SELECT Status, AssignedAgentId, AppUserId, Title
                    FROM PropertyRequest WITH (UPDLOCK, HOLDLOCK)
                    WHERE PropertyRequestId=@id
                    """,
                    new { id }, transaction);
                if (request is null) throw new KeyNotFoundException("İlan talebi bulunamadı.");
                if (request.AssignedAgentId != agentId) throw new UnauthorizedAccessException("Bu talep size atanmamış.");
                if (request.Status is "Published" or "Rejected" or "Cancelled")
                    throw new InvalidOperationException("Sonlandırılmış bir talep onaya gönderilemez.");
                if (request.Status == "Reviewing")
                    throw new InvalidOperationException("Bu talep zaten yönetici onayında.");
                if (request.Status != "Preparing")
                    throw new InvalidOperationException("Talebi onaya göndermeden önce süreci 'İlan hazırlanıyor' olarak güncelleyin.");

                var hasDraft = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM PropertyRequest WHERE PropertyRequestId=@id AND ConvertedProductId IS NOT NULL",
                    new { id }, transaction);
                if (hasDraft == 0)
                    throw new InvalidOperationException("Onaya göndermek için önce taslak ilanı kaydedin.");

                await connection.ExecuteAsync(
                    """
                       UPDATE PropertyRequest SET Status='Reviewing', LastStatusAt=SYSUTCDATETIME() WHERE PropertyRequestId=@id;
                       INSERT INTO PropertyRequestStatusHistory
                           (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, CustomerMessage)
                       VALUES (@id, @oldStatus, 'Reviewing', @agentId, @customerMessage);
                       """,
                    new { id, oldStatus = request.Status, agentId, customerMessage }, transaction);

                if (request.AppUserId.HasValue)
                {
                    await _notificationRepository.InsertNotificationAsync(connection, transaction, new NotificationInsertModel
                    {
                        RecipientUserId = request.AppUserId.Value,
                        Type = NotificationType.PropertyRequestStatusChanged,
                        Title = "Talep Durumu Güncellendi",
                        Message = customerMessage,
                        EntityType = "PropertyRequest",
                        EntityId = id,
                        ActionUrl = "/Profile/Index#v-pills-requests",
                        DeduplicationKey = $"request_status:{id}:Reviewing"
                    });
                }

                await _notificationRepository.InsertAdminNotificationsForPropertyRequestReadyForApprovalAsync(
                    connection, transaction, id, request.Title);

                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        public async Task CancelByUserAsync(int id, int userId)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                var request = await connection.QuerySingleOrDefaultAsync<UserCancellationState>(
                    "SELECT AppUserId, Status, Title FROM PropertyRequest WITH (UPDLOCK, HOLDLOCK) WHERE PropertyRequestId=@id",
                    new { id }, transaction);

                if (request is null)
                    throw new KeyNotFoundException("İlan talebi bulunamadı.");
                if (request.AppUserId != userId)
                    throw new UnauthorizedAccessException("Bu talebi iptal etme yetkiniz yok.");
                if (request.Status is not ("Pending" or "Reviewing"))
                    throw new InvalidOperationException("Yalnızca henüz danışmana atanmamış talepler iptal edilebilir.");

                await connection.ExecuteAsync(
                    """
                       UPDATE PropertyRequest
                       SET Status='Cancelled', LastStatusAt=SYSUTCDATETIME()
                       WHERE PropertyRequestId=@id;

                       INSERT INTO PropertyRequestStatusHistory
                           (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, InternalNote, CustomerMessage)
                       VALUES
                           (@id, @oldStatus, 'Cancelled', @userId, NULL, N'Talebinizi iptal ettiniz.');
                       """,
                    new { id, oldStatus = request.Status, userId }, transaction);

                await _notificationRepository.InsertNotificationAsync(connection, transaction, new NotificationInsertModel
                {
                    RecipientUserId = userId,
                    Type = NotificationType.PropertyRequestStatusChanged,
                    Title = "Talep İptal Edildi",
                    Message = $"\"{request.Title}\" başlıklı ilan talebiniz iptal edildi.",
                    EntityType = "PropertyRequest",
                    EntityId = id,
                    ActionUrl = "/Profile/Index#v-pills-requests",
                    DeduplicationKey = $"request_status:{id}:Cancelled"
                });

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static async Task<List<ResultPropertyRequestDto>> GetRequestsAsync(IDbConnection connection, int? userId, int? agentId)
        {
            const string sql = """
                SELECT pr.*, c.CategoryName,
                       a.NameSurname AS AssignedAgentName, a.Title AS AssignedAgentTitle,
                       a.PhoneNumber AS AssignedAgentPhone, a.ImageUrl AS AssignedAgentImageUrl
                FROM PropertyRequest pr
                LEFT JOIN Category c ON pr.CategoryID=c.CategoryID
                LEFT JOIN AppUser a ON pr.AssignedAgentId=a.UserId
                WHERE (@userId IS NULL OR pr.AppUserId=@userId)
                  AND (@agentId IS NULL OR pr.AssignedAgentId=@agentId)
                ORDER BY pr.PropertyRequestId DESC;
                """;
            var requests = (await connection.QueryAsync<ResultPropertyRequestDto>(sql, new { userId, agentId })).ToList();
            if (requests.Count == 0) return requests;
            var histories = await connection.QueryAsync<HistoryRow>(
                """
                   SELECT PropertyRequestId, NewStatus, ChangedAt, CustomerMessage
                   FROM PropertyRequestStatusHistory
                   WHERE PropertyRequestId IN @ids ORDER BY ChangedAt, PropertyRequestStatusHistoryId
                   """,
                new { ids = requests.Select(x => x.PropertyRequestId).ToArray() });
            var lookup = histories.GroupBy(x => x.PropertyRequestId).ToDictionary(x => x.Key, x => x.Select(h => new PropertyRequestStatusHistoryDto
            { NewStatus = h.NewStatus, ChangedAt = h.ChangedAt, CustomerMessage = h.CustomerMessage }).ToList());
            foreach (var request in requests)
                if (lookup.TryGetValue(request.PropertyRequestId, out var history)) request.StatusHistory = history;
            return requests;
        }

        private static string GetSafeStatusMessage(string title, string status) => status switch
        {
            "ContactAttempted" => "Talebinizle ilgili danışmanınız sizinle iletişime geçmeye çalıştı.",
            "Contacted" => "Talebinizle ilgili danışmanınız sizinle iletişime geçti.",
            "AppointmentScheduled" => "İlanınız için randevu planlandı.",
            "Preparing" => "İlanınız danışman tarafından hazırlanıyor.",
            "Reviewing" => "İlanınız danışman tarafından hazırlandı ve yönetici onayına gönderildi.",
            "Published" => "İlanınız yayına alındı.",
            "Rejected" => "Talebiniz bu aşamada işleme alınamadı.",
            "Cancelled" => "Talebiniz iptal edildi.",
            _ => $"\"{title}\" başlıklı ilan talebinizin durumu güncellendi: {status}"
        };

        private sealed class RequestAssignmentState
        {
            public int PropertyRequestId { get; set; }
            public int? AssignedAgentId { get; set; }
            public int? AppUserId { get; set; }
            public int? ConvertedProductId { get; set; }
            public string Status { get; set; } = "";
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public decimal? Price { get; set; }
            public string City { get; set; } = "";
            public string District { get; set; } = "";
            public int CategoryID { get; set; }
        }
        private sealed class RequestProgressState
        {
            public string Status { get; set; } = "";
            public int? AssignedAgentId { get; set; }
            public int? AppUserId { get; set; }
            public string Title { get; set; } = "";
        }
        private sealed class UserCancellationState
        {
            public int? AppUserId { get; set; }
            public string Status { get; set; } = "";
            public string Title { get; set; } = "";
        }
        private static int StatusRank(string status) => status switch
        {
            "Assigned" => 0,
            "ContactAttempted" => 1,
            "Contacted" => 2,
            "AppointmentScheduled" => 3,
            "Preparing" => 4,
            _ => -1
        };
        private sealed class HistoryRow
        {
            public int PropertyRequestId { get; set; }
            public string NewStatus { get; set; } = "";
            public DateTime ChangedAt { get; set; }
            public string? CustomerMessage { get; set; }
        }
    }
}

