using System.Collections.Concurrent;
using Dapper;
using RealEstate_Dapper_Api.Dtos.LoginDtos;
using RealEstate_Dapper_Api.Dtos.RegisterDtos;
using RealEstate_Dapper_Api.Enums;
using RealEstate_Dapper_Api.Helpers;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Tools;

namespace RealEstate_Dapper_Api.Repositories.AuthRepository;

public sealed class AuthRepository : IAuthRepository
{
    private const int MaxFailedAttempts = 5;
    private const int LockoutMinutes = 15;

    /// <summary>Bilinen bir BCrypt hash'i; kullanıcı bulunamadığında yanıt süresini eşitlemek için doğrulanır.</summary>
    private const string DummyPasswordHash = "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy";

    private const string LegacyAgentPassword = "123456";

    private const byte MemberRoleType = (byte)RoleType.Member;

    private static readonly ConcurrentDictionary<string, (int FailedCount, DateTime LockoutEnd)> LoginAttempts =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly Context _context;

    public AuthRepository(Context context)
    {
        _context = context;
    }

    public async Task<AuthenticationResult> AuthenticateAsync(CreateLoginDto loginDto)
    {
        var attemptKey = loginDto.Username.Trim();

        if (LoginAttempts.TryGetValue(attemptKey, out var attemptInfo)
            && attemptInfo.FailedCount >= MaxFailedAttempts
            && attemptInfo.LockoutEnd > DateTime.UtcNow)
        {
            return AuthenticationResult.LockedOut(attemptInfo.LockoutEnd - DateTime.UtcNow);
        }

        const string query = """
            SELECT UserId, Username, Password, RoleType, AuthVersion
            FROM AppUser
            WHERE Username = @username AND IsActive = 1
            """;

        AuthUserRecord? user;
        using (var connection = _context.CreateConnection())
        {
            user = await connection.QueryFirstOrDefaultAsync<AuthUserRecord>(query, new { username = attemptKey });
        }

        if (user is null)
        {
            BCrypt.Net.BCrypt.Verify(loginDto.Password, DummyPasswordHash);
            RecordFailedAttempt(attemptKey);
            return AuthenticationResult.InvalidCredentials();
        }

        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
        {
            RecordFailedAttempt(attemptKey);
            return AuthenticationResult.InvalidCredentials();
        }

        var role = RoleTypeHelper.Parse(user.RoleType);
        LoginAttempts.TryRemove(attemptKey, out _);

        if (role == RoleType.Agent && string.Equals(loginDto.Password, LegacyAgentPassword, StringComparison.Ordinal))
        {
            return AuthenticationResult.PasswordSetupRequired();
        }

        return AuthenticationResult.Success(new GetCheckAppUserViewModel
        {
            Id = user.UserId,
            Username = user.Username,
            Role = role.ToString(),
            AuthVersion = user.AuthVersion,
            IsExist = true
        });
    }

    public async Task<bool> RegisterMemberAsync(CreateRegisterDto createRegisterDto)
    {
        const string duplicateQuery = "SELECT COUNT(1) FROM AppUser WHERE Username = @username OR Email = @email";
        const string insertQuery = """
            INSERT INTO AppUser (NameSurname, Username, Email, PhoneNumber, Password, RoleType, IsActive)
            VALUES (@nameSurname, @username, @email, @phoneNumber, @password, @roleType, 1)
            """;

        var username = createRegisterDto.Username.Trim();
        var email = createRegisterDto.Email.Trim();

        using var connection = _context.CreateConnection();
        var existingCount = await connection.ExecuteScalarAsync<int>(duplicateQuery, new { username, email });
        if (existingCount > 0)
        {
            return false;
        }

        await connection.ExecuteAsync(insertQuery, new
        {
            nameSurname = createRegisterDto.Name.Trim(),
            username,
            email,
            phoneNumber = createRegisterDto.PhoneNumber.Trim(),
            password = BCrypt.Net.BCrypt.HashPassword(createRegisterDto.Password),
            roleType = MemberRoleType
        });

        return true;
    }

    private static void RecordFailedAttempt(string attemptKey)
    {
        LoginAttempts.AddOrUpdate(
            attemptKey,
            (1, DateTime.UtcNow.AddMinutes(LockoutMinutes)),
            (_, oldInfo) => oldInfo.LockoutEnd < DateTime.UtcNow
                ? (1, DateTime.UtcNow.AddMinutes(LockoutMinutes))
                : (oldInfo.FailedCount + 1, DateTime.UtcNow.AddMinutes(LockoutMinutes)));
    }

    private sealed class AuthUserRecord
    {
        public int UserId { get; init; }
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public byte RoleType { get; init; }
        public int AuthVersion { get; init; }
    }
}
