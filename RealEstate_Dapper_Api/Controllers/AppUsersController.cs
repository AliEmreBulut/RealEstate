using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Repositories.AppUserRepository;
using System.Security.Claims;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppUsersController : ControllerBase
    {
        private readonly IAppUserRepository _appUserRepository;

        public AppUsersController(IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllAppUsers([FromQuery] int? roleId = null)
        {
            var values = await _appUserRepository.GetAllAppUsersAsync(roleId);
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAppUserByUserId(int id)
        {
            if (!CanAccessUser(id))
                return Forbid();

            var value = await _appUserRepository.GetAppUserByUserIdAsync(id);
            if (value == null) return NotFound("Kullanıcı bulunamadı.");
            return Ok(value);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAppUser(RealEstate_Dapper_Api.Dtos.AppUserDtos.UpdateAppUserDto updateAppUserDto)
        {
            if (!CanAccessUser(updateAppUserDto.UserId))
                return Forbid();

            await _appUserRepository.UpdateAppUserAsync(updateAppUserDto);
            return Ok("Kullanıcı bilgileri başarıyla güncellendi.");
        }

        private bool CanAccessUser(int userId)
        {
            if (User.IsInRole("Admin"))
                return true;

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return currentUserId != null && int.TryParse(currentUserId, out var parsedId) && parsedId == userId;
        }
    }
}
