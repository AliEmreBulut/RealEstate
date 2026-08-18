
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;
using RealEstate_Dapper_Api.Repositories.EmployeeRepository;
using System.Security.Claims;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> EmployeeList()
        {
            var values = await _employeeRepository.GetAllEmployeeAsync();
            return Ok(values);
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EmployeeAdminList()
        {
            return Ok(await _employeeRepository.GetAllEmployeeForAdminAsync());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDto createEmployeeDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createEmployeeDto == null) return BadRequest("Geçersiz veri gönderildi.");
            var invitation = await _employeeRepository.CreateEmployee(createEmployeeDto);
            return Ok(invitation);
        }

        [HttpPost("{id}/invitation")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RenewInvitation(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            return Ok(await _employeeRepository.RenewInvitationAsync(id));
        }

        [HttpPost("accept-invitation")]
        [AllowAnonymous]
        public async Task<IActionResult> AcceptInvitation(AcceptEmployeeInvitationDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _employeeRepository.AcceptInvitationAsync(dto);
            return Ok("Şifreniz oluşturuldu. Giriş yapabilirsiniz.");
        }

        [HttpPost("{id}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateEmployee(int id, DeactivateEmployeeDto dto)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            if (!TryGetCurrentUserId(out var changedByUserId)) return Unauthorized();
            return Ok(await _employeeRepository.DeactivateEmployeeAsync(id, dto, changedByUserId));
        }

        [HttpPost("{id}/reactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ReactivateEmployee(int id, DeactivateEmployeeDto dto)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            if (!TryGetCurrentUserId(out var changedByUserId)) return Unauthorized();
            return Ok(await _employeeRepository.ReactivateEmployeeAsync(id, dto.Reason, changedByUserId));
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEmployee(UpdateEmployeeDto updateEmployeeDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (updateEmployeeDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _employeeRepository.UpdateEmployee(updateEmployeeDto);
            return Ok("Başarıyla güncellendi.");
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var value = await _employeeRepository.GetEmployee(id);
            if (value == null) return NotFound("İlgili kayıt bulunamadı.");
            return Ok(value);
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out userId);
        }
    }
}

