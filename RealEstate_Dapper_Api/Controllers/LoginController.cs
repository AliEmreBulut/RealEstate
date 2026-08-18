using Dapper;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.LoginDtos;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Tools;
using System.Collections.Concurrent;
using RealEstate_Dapper_Api.Helpers;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly Context _context;
        private readonly JwtTokenGenerator _tokenGenerator;
        private static readonly ConcurrentDictionary<string, (int FailedCount, DateTime LockoutEnd)> LoginAttempts =
            new(StringComparer.OrdinalIgnoreCase);
        private const string InvalidCredentialsMessage = "Geçersiz kullanıcı adı veya şifre.";
        private const string DummyPasswordHash = "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy";

        public LoginController(Context context, JwtTokenGenerator tokenGenerator)
        {
            _context = context;
            _tokenGenerator = tokenGenerator;
        }

        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("Login")]
        public async Task<IActionResult> SignIn(CreateLoginDto loginDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var attemptKey = loginDto.Username.Trim();

            // Brute force kontrolü
            if (LoginAttempts.TryGetValue(attemptKey, out var attemptInfo))
            {
                if (attemptInfo.FailedCount >= 5 && attemptInfo.LockoutEnd > DateTime.UtcNow)
                {
                    Response.Headers.RetryAfter = Math.Ceiling(
                        (attemptInfo.LockoutEnd - DateTime.UtcNow).TotalSeconds).ToString();
                    return StatusCode(
                        StatusCodes.Status429TooManyRequests,
                        "Çok fazla başarısız deneme yaptınız. Lütfen daha sonra tekrar deneyiniz."
                    );
                }
            }

            string query = "Select UserId AS Id, Username, Password, RoleType, AuthVersion From AppUser Where Username=@username AND IsActive=1";

            var parameters = new DynamicParameters();
            parameters.Add("@username", attemptKey);
            using (var connection = _context.CreateConnection())
            {

                var user = await connection.QueryFirstOrDefaultAsync<dynamic>(query, parameters);
                
                if (user == null)
                {
                    BCrypt.Net.BCrypt.Verify(loginDto.Password, DummyPasswordHash);
                    RecordFailedAttempt(attemptKey);
                    return BadRequest(InvalidCredentialsMessage);
                }

                if(BCrypt.Net.BCrypt.Verify(loginDto.Password, (string)user.Password))
                {
                    var role = RoleTypeHelper.Parse(user.RoleType);
                    if (role == RealEstate_Dapper_Api.Enums.RoleType.Agent
                        && string.Equals(loginDto.Password, "123456", StringComparison.Ordinal))
                    {
                        LoginAttempts.TryRemove(attemptKey, out _);
                        return StatusCode(
                            StatusCodes.Status403Forbidden,
                            "Bu hesap güvenli şifre kurulumuna geçirilmelidir. Yöneticinizden yeni davet bağlantısı isteyin."
                        );
                    }

                    // Reset failed attempts
                    LoginAttempts.TryRemove(attemptKey, out _);

                    var values = new GetCheckAppUserViewModel
                    {
                        Id = Convert.ToInt32(user.Id),
                        Username = (string)user.Username,
                        Role = role.ToString(),
                        AuthVersion = Convert.ToInt32(user.AuthVersion),
                        IsExist = true
                    };
                    var token = _tokenGenerator.GenerateToken(values);

                    return Ok(token);
                }
                else
                {
                    RecordFailedAttempt(attemptKey);
                    return BadRequest(InvalidCredentialsMessage);
                }

            }

        }

        private static void RecordFailedAttempt(string attemptKey)
        {
            LoginAttempts.AddOrUpdate(
                attemptKey,
                (1, DateTime.UtcNow.AddMinutes(15)),
                (_, oldInfo) => oldInfo.LockoutEnd < DateTime.UtcNow
                    ? (1, DateTime.UtcNow.AddMinutes(15))
                    : (oldInfo.FailedCount + 1, DateTime.UtcNow.AddMinutes(15))
            );
        }

    }
}
