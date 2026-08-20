using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RealEstate_Dapper_Api.Dtos.RegisterDtos;
using RealEstate_Dapper_Api.Repositories.AuthRepository;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;

        public RegisterController(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("Register")]
        public async Task<IActionResult> CreateUser(CreateRegisterDto createRegisterDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _authRepository.RegisterMemberAsync(createRegisterDto);
            if (!created)
            {
                return BadRequest("Bu kullanıcı adı veya e-posta adresi zaten kullanılmaktadır.");
            }

            return Ok("Kullanıcı kaydı başarıyla oluşturuldu.");
        }
    }
}
