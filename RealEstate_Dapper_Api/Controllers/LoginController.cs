using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RealEstate_Dapper_Api.Dtos.LoginDtos;
using RealEstate_Dapper_Api.Repositories.AuthRepository;
using RealEstate_Dapper_Api.Tools;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private const string InvalidCredentialsMessage = "Geçersiz kullanıcı adı veya şifre.";
        private const string LockedOutMessage = "Çok fazla başarısız deneme yaptınız. Lütfen daha sonra tekrar deneyiniz.";
        private const string PasswordSetupMessage =
            "Bu hesap güvenli şifre kurulumuna geçirilmelidir. Yöneticinizden yeni davet bağlantısı isteyin.";

        private readonly IAuthRepository _authRepository;
        private readonly JwtTokenGenerator _tokenGenerator;

        public LoginController(IAuthRepository authRepository, JwtTokenGenerator tokenGenerator)
        {
            _authRepository = authRepository;
            _tokenGenerator = tokenGenerator;
        }

        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("Login")]
        public async Task<IActionResult> SignIn(CreateLoginDto loginDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _authRepository.AuthenticateAsync(loginDto);

            switch (result.Status)
            {
                case AuthenticationStatus.LockedOut:
                    Response.Headers.RetryAfter =
                        Math.Ceiling(result.RetryAfter!.Value.TotalSeconds).ToString();
                    return StatusCode(StatusCodes.Status429TooManyRequests, LockedOutMessage);

                case AuthenticationStatus.PasswordSetupRequired:
                    return StatusCode(StatusCodes.Status403Forbidden, PasswordSetupMessage);

                case AuthenticationStatus.Success:
                    return Ok(_tokenGenerator.GenerateToken(result.User!));

                default:
                    return BadRequest(InvalidCredentialsMessage);
            }
        }
    }
}
