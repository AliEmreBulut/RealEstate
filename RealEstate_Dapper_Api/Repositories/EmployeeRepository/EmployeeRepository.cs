using Dapper;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.EmployeeRepository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly Context _context;

        public EmployeeRepository(Context context)
        {
            _context = context;
        }

        public async Task<EmployeeInvitationResultDto> CreateEmployee(CreateEmployeeDto createEmployeeDto)
        {
            var username = createEmployeeDto.Mail.Trim();
            var email = createEmployeeDto.Mail.Trim();
            var invitation = CreateInvitation();
            var placeholderPassword = BCrypt.Net.BCrypt.HashPassword(
                WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32)));

            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                var exists = await connection.ExecuteScalarAsync<bool>(
                    """
                    SELECT CASE WHEN EXISTS (
                        SELECT 1 FROM AppUser WITH (UPDLOCK, HOLDLOCK)
                        WHERE (Email = @email OR Username = @username)
                          AND (IsActive = 1 OR PasswordSetupTokenHash IS NOT NULL)
                    ) THEN 1 ELSE 0 END;
                    """,
                    new { email, username },
                    transaction);
                if (exists)
                    throw new ArgumentException("Bu e-posta adresiyle kayıtlı veya davet bekleyen bir kullanıcı zaten var.");

                var employeeId = await connection.ExecuteScalarAsync<int>(
                    """
                    INSERT INTO AppUser
                        (Username, Password, RoleType, NameSurname, Email, PhoneNumber, ImageUrl,
                         Title, IsActive, PasswordSetupTokenHash, PasswordSetupExpiresAt)
                    OUTPUT INSERTED.UserId
                    VALUES
                        (@username, @password, @roleType, @name, @email, @phoneNumber, @imageUrl,
                         @title, 0, @tokenHash, @expiresAtUtc);
                    """,
                    new
                    {
                        username,
                        password = placeholderPassword,
                        roleType = (byte)RoleType.Agent,
                        name = createEmployeeDto.Name.Trim(),
                        email,
                        phoneNumber = createEmployeeDto.PhoneNumber.Trim(),
                        imageUrl = createEmployeeDto.ImageUrl.Trim(),
                        title = createEmployeeDto.Title.Trim(),
                        tokenHash = invitation.TokenHash,
                        invitation.ExpiresAtUtc
                    },
                    transaction);

                transaction.Commit();
                return new EmployeeInvitationResultDto
                {
                    EmployeeId = employeeId,
                    Token = invitation.Token,
                    ExpiresAtUtc = invitation.ExpiresAtUtc
                };
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<EmployeeInvitationResultDto> RenewInvitationAsync(int id)
        {
            var invitation = CreateInvitation();
            using var connection = _context.CreateConnection();
            var affected = await connection.ExecuteAsync(
                """
                UPDATE AppUser
                SET PasswordSetupTokenHash=@tokenHash, PasswordSetupExpiresAt=@expiresAtUtc,
                    IsActive=0, AuthVersion=AuthVersion+1
                WHERE UserId=@id AND RoleType=@agentRole
                  AND (IsActive=1 OR PasswordSetupTokenHash IS NOT NULL);
                """,
                new
                {
                    id,
                    agentRole = (byte)RoleType.Agent,
                    tokenHash = invitation.TokenHash,
                    invitation.ExpiresAtUtc
                });
            if (affected != 1)
                throw new KeyNotFoundException("Davet oluşturulabilecek danışman bulunamadı.");

            return new EmployeeInvitationResultDto
            {
                EmployeeId = id,
                Token = invitation.Token,
                ExpiresAtUtc = invitation.ExpiresAtUtc
            };
        }

        public async Task AcceptInvitationAsync(AcceptEmployeeInvitationDto dto)
        {
            var tokenHash = HashToken(dto.Token);
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                var employee = await connection.QuerySingleOrDefaultAsync<InvitationEmployeeState>(
                    """
                    SELECT UserId, Username, Email
                    FROM AppUser WITH (UPDLOCK, HOLDLOCK)
                    WHERE PasswordSetupTokenHash=@tokenHash
                      AND PasswordSetupExpiresAt >= SYSUTCDATETIME()
                      AND RoleType=@agentRole AND IsActive=0;
                    """,
                    new { tokenHash, agentRole = (byte)RoleType.Agent },
                    transaction);
                if (employee is null)
                    throw new ArgumentException("Davet bağlantısı geçersiz veya süresi dolmuş.");

                if (dto.Password.Contains(employee.Username, StringComparison.OrdinalIgnoreCase)
                    || (!string.IsNullOrWhiteSpace(employee.Email)
                        && dto.Password.Contains(employee.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ArgumentException("Şifre kullanıcı adı veya e-posta adresini içeremez.");
                }

                var affected = await connection.ExecuteAsync(
                    """
                    UPDATE AppUser
                    SET Password=@password, IsActive=1, AuthVersion=AuthVersion+1,
                        PasswordSetupTokenHash=NULL, PasswordSetupExpiresAt=NULL
                    WHERE UserId=@userId AND PasswordSetupTokenHash=@tokenHash AND IsActive=0;
                    """,
                    new
                    {
                        employee.UserId,
                        tokenHash,
                        password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
                    },
                    transaction);
                if (affected != 1)
                    throw new InvalidOperationException("Davet daha önce kullanılmış.");

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<EmployeeLifecycleResultDto> DeactivateEmployeeAsync(
            int id,
            DeactivateEmployeeDto dto,
            int changedByUserId)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            var batchId = Guid.NewGuid();

            try
            {
                var source = await connection.QuerySingleOrDefaultAsync<EmployeeState>(
                    "SELECT RoleType, IsActive FROM AppUser WITH (UPDLOCK, HOLDLOCK) WHERE UserId = @id",
                    new { id },
                    transaction
                );

                if (source is null)
                    throw new KeyNotFoundException("Personel bulunamadı.");
                if (source.RoleType != (byte)RoleType.Agent)
                    throw new ArgumentException("Yalnızca danışman rolündeki personel pasifleştirilebilir.");
                if (!source.IsActive)
                    throw new ArgumentException("Personel zaten pasif durumda.");

                var productCount = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM Product WITH (UPDLOCK, HOLDLOCK) WHERE AppUserId = @id",
                    new { id },
                    transaction
                );
                var requestCount = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM PropertyRequest WITH (UPDLOCK, HOLDLOCK) WHERE AssignedAgentId = @id AND Status NOT IN ('Published','Rejected','Cancelled')",
                    new { id }, transaction);

                if (productCount > 0 || requestCount > 0)
                {
                    if (!dto.TargetEmployeeId.HasValue || dto.TargetEmployeeId.Value <= 0)
                        throw new ArgumentException("İlanı bulunan personel için devralacak danışman seçilmelidir.");
                    if (dto.TargetEmployeeId.Value == id)
                        throw new ArgumentException("Personel kendi ilanlarını devralamaz.");

                    var target = await connection.QuerySingleOrDefaultAsync<EmployeeState>(
                        "SELECT RoleType, IsActive FROM AppUser WITH (UPDLOCK, HOLDLOCK) WHERE UserId = @targetId",
                        new { targetId = dto.TargetEmployeeId.Value },
                        transaction
                    );
                    if (target is null || target.RoleType != (byte)RoleType.Agent || !target.IsActive)
                        throw new ArgumentException("Devralacak kişi aktif bir danışman olmalıdır.");

                    await connection.ExecuteAsync(
                        @"INSERT INTO ProductAssignmentHistory
                          (ProductId, FromAppUserId, ToAppUserId, ChangedByUserId, Reason, ChangeType, BatchId)
                          SELECT ProductID, @sourceId, @targetId, @changedByUserId, @reason, 'EmployeeDeactivation', @batchId
                          FROM Product WHERE AppUserId = @sourceId;

                          UPDATE Product SET AppUserId = @targetId WHERE AppUserId = @sourceId;",
                        new
                        {
                            sourceId = id,
                            targetId = dto.TargetEmployeeId.Value,
                            changedByUserId,
                            reason = NormalizeReason(dto.Reason),
                            batchId
                        },
                        transaction
                    );

                    await connection.ExecuteAsync(
                        """
                        INSERT INTO PropertyRequestStatusHistory
                            (PropertyRequestId, OldStatus, NewStatus, ChangedByUserId, InternalNote, CustomerMessage)
                        SELECT PropertyRequestId, Status, Status, @changedByUserId, @reason,
                               N'Talebiniz yeni bir danışmana devredildi.'
                        FROM PropertyRequest
                        WHERE AssignedAgentId=@sourceId AND Status NOT IN ('Published','Rejected','Cancelled');

                        UPDATE PropertyRequest
                        SET AssignedAgentId=@targetId, AssignedByUserId=@changedByUserId,
                            AssignedAt=SYSUTCDATETIME(), LastStatusAt=SYSUTCDATETIME()
                        WHERE AssignedAgentId=@sourceId AND Status NOT IN ('Published','Rejected','Cancelled');
                        """,
                        new
                        {
                            sourceId = id,
                            targetId = dto.TargetEmployeeId.Value,
                            changedByUserId,
                            reason = NormalizeReason(dto.Reason)
                        }, transaction);
                }

                await connection.ExecuteAsync(
                    @"INSERT INTO UserStatusHistory
                      (AppUserId, OldIsActive, NewIsActive, ChangedByUserId, Reason, BatchId)
                      VALUES (@id, 1, 0, @changedByUserId, @reason, @batchId);

                      UPDATE AppUser
                      SET IsActive = 0, AuthVersion = AuthVersion + 1
                      WHERE UserId = @id AND RoleType = @agentRole AND IsActive = 1;",
                    new
                    {
                        id,
                        changedByUserId,
                        reason = NormalizeReason(dto.Reason),
                        batchId,
                        agentRole = (byte)RoleType.Agent
                    },
                    transaction
                );

                transaction.Commit();
                return new EmployeeLifecycleResultDto
                {
                    EmployeeId = id,
                    TransferredProductCount = productCount,
                    BatchId = batchId,
                    IsActive = false
                };
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<EmployeeLifecycleResultDto> ReactivateEmployeeAsync(
            int id,
            string? reason,
            int changedByUserId)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            var batchId = Guid.NewGuid();

            try
            {
                var employee = await connection.QuerySingleOrDefaultAsync<EmployeeState>(
                    "SELECT Username, RoleType, IsActive, PasswordSetupTokenHash FROM AppUser WITH (UPDLOCK, HOLDLOCK) WHERE UserId = @id",
                    new { id },
                    transaction
                );
                if (employee is null)
                    throw new KeyNotFoundException("Personel bulunamadı.");
                if (employee.RoleType != (byte)RoleType.Agent)
                    throw new ArgumentException("Yalnızca danışman rolündeki personel aktifleştirilebilir.");
                if (employee.IsActive)
                    throw new ArgumentException("Personel zaten aktif durumda.");
                if (employee.PasswordSetupTokenHash is not null)
                    throw new ArgumentException("Davet bekleyen personel yeniden aktifleştirilemez; davet bağlantısı yenilenmelidir.");

                var usernameInUse = await connection.ExecuteScalarAsync<bool>(
                    @"SELECT CASE WHEN EXISTS (
                        SELECT 1 FROM AppUser WITH (UPDLOCK, HOLDLOCK)
                        WHERE Username = @username AND IsActive = 1 AND UserId <> @id
                    ) THEN 1 ELSE 0 END",
                    new { employee.Username, id },
                    transaction
                );
                if (usernameInUse)
                    throw new ArgumentException("Kullanıcı adı başka bir aktif kullanıcı tarafından kullanılıyor.");

                await connection.ExecuteAsync(
                    @"INSERT INTO UserStatusHistory
                      (AppUserId, OldIsActive, NewIsActive, ChangedByUserId, Reason, BatchId)
                      VALUES (@id, 0, 1, @changedByUserId, @reason, @batchId);

                      UPDATE AppUser
                      SET IsActive = 1, AuthVersion = AuthVersion + 1
                      WHERE UserId = @id AND RoleType = @agentRole AND IsActive = 0;",
                    new
                    {
                        id,
                        changedByUserId,
                        reason = NormalizeReason(reason),
                        batchId,
                        agentRole = (byte)RoleType.Agent
                    },
                    transaction
                );

                transaction.Commit();
                return new EmployeeLifecycleResultDto
                {
                    EmployeeId = id,
                    BatchId = batchId,
                    IsActive = true
                };
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<List<ResultEmployeeDto>> GetAllEmployeeAsync()
        {
            string query = @"
                SELECT 
                    UserId AS EmployeeID, 
                    NameSurname AS Name, 
                    Title, 
                    Email AS Mail, 
                    PhoneNumber, 
                    ImageUrl, 
                    IsActive AS Status 
                FROM AppUser 
                WHERE RoleType = @agentRole AND IsActive = 1
                ORDER BY UserId DESC";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultEmployeeDto>(query, new { agentRole = (byte)RoleType.Agent });
                return values.ToList();
            }
        }

        public async Task<List<ResultEmployeeDto>> GetAllEmployeeForAdminAsync()
        {
            const string query = @"
                SELECT u.UserId AS EmployeeID,
                       u.NameSurname AS Name,
                       u.Title,
                       u.Email AS Mail,
                       u.PhoneNumber,
                       u.ImageUrl,
                       u.IsActive AS Status,
                       CASE WHEN u.PasswordSetupTokenHash IS NOT NULL THEN 1 ELSE 0 END AS InvitationPending,
                       u.PasswordSetupExpiresAt AS InvitationExpiresAtUtc,
                       (SELECT COUNT(*) FROM Product p WHERE p.AppUserId = u.UserId) AS ListingCount
                FROM AppUser u
                WHERE u.RoleType = @agentRole
                ORDER BY u.IsActive DESC, u.UserId DESC";

            using var connection = _context.CreateConnection();
            return (await connection.QueryAsync<ResultEmployeeDto>(
                query,
                new { agentRole = (byte)RoleType.Agent }
            )).ToList();
        }

        public async Task<GetByIdEmployeeDto?> GetEmployee(int id)
        {
            string query = @"
                SELECT 
                    UserId AS EmployeeID, 
                    NameSurname AS Name, 
                    Title, 
                    Email AS Mail, 
                    PhoneNumber, 
                    ImageUrl, 
                    IsActive AS Status 
                FROM AppUser 
                WHERE UserId = @id AND RoleType = @agentRole";

            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            parameters.Add("@agentRole", (byte)RoleType.Agent);

            using (var connection = _context.CreateConnection())
            {
                var value = await connection.QueryFirstOrDefaultAsync<GetByIdEmployeeDto>(query, parameters);
                return value;
            }         
        }

        public async Task UpdateEmployee(UpdateEmployeeDto updateEmployeeDto)
        {
            string query = @"
                UPDATE AppUser 
                SET NameSurname=@name, Title=@title, Email=@mail, PhoneNumber=@phoneNumber, ImageUrl=@imageUrl 
                WHERE UserId=@id AND RoleType=@agentRole";  

            var parameters = new DynamicParameters();
            parameters.Add("@name", updateEmployeeDto.Name);
            parameters.Add("@title", updateEmployeeDto.Title);
            parameters.Add("@mail", updateEmployeeDto.Mail);
            parameters.Add("@phoneNumber", updateEmployeeDto.PhoneNumber);
            parameters.Add("@imageUrl", updateEmployeeDto.ImageUrl);
            parameters.Add("@id", updateEmployeeDto.EmployeeID);
            parameters.Add("@agentRole", (byte)RoleType.Agent);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        private static string? NormalizeReason(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                return null;

            var normalized = reason.Trim();
            return normalized.Length <= 500 ? normalized : normalized[..500];
        }

        private static InvitationToken CreateInvitation()
        {
            var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
            return new InvitationToken(token, HashToken(token), DateTime.UtcNow.AddHours(24));
        }

        private static byte[] HashToken(string token) =>
            SHA256.HashData(Encoding.UTF8.GetBytes(token));

        private sealed class EmployeeState
        {
            public string Username { get; set; } = string.Empty;
            public int RoleType { get; set; }
            public bool IsActive { get; set; }
            public byte[]? PasswordSetupTokenHash { get; set; }
        }

        private sealed class InvitationEmployeeState
        {
            public int UserId { get; set; }
            public string Username { get; set; } = string.Empty;
            public string? Email { get; set; }
        }

        private sealed record InvitationToken(string Token, byte[] TokenHash, DateTime ExpiresAtUtc);
    }
}
