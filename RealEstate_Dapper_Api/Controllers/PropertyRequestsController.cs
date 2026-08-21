using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_Api.Repositories.PropertyRequestRepository;
using System.Security.Claims;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyRequestsController : ControllerBase
    {
        private static readonly HashSet<string> AgentStatuses = new(
            ["ContactAttempted", "Contacted", "AppointmentScheduled", "Preparing"],
            StringComparer.OrdinalIgnoreCase
        );
        private static readonly HashSet<string> AdminStatuses = new(
            ["Reviewing", "Rejected", "Cancelled"], StringComparer.OrdinalIgnoreCase);
        private readonly IPropertyRequestRepository _propertyRequestRepository;

        public PropertyRequestsController(IPropertyRequestRepository propertyRequestRepository)
        {
            _propertyRequestRepository = propertyRequestRepository;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PropertyRequestList()
        {
            var values = await _propertyRequestRepository.GetAllPropertyRequestAsync();
            return Ok(values);
        }

        [HttpPost]
        [Authorize(Roles = "Member")]
        public async Task<IActionResult> CreatePropertyRequest(CreatePropertyRequestDto createPropertyRequestDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createPropertyRequestDto == null) return BadRequest("Geçersiz veri gönderildi.");

            var currentUserId = GetCurrentUserId();
            if (createPropertyRequestDto.AppUserId.HasValue
                && !CanAccessUser(createPropertyRequestDto.AppUserId.Value))
            {
                return Forbid();
            }

            if (!createPropertyRequestDto.AppUserId.HasValue && currentUserId.HasValue)
                createPropertyRequestDto.AppUserId = currentUserId;

            var created = await _propertyRequestRepository.CreatePropertyRequestAsync(createPropertyRequestDto);
            return Ok(created
                ? "Talebiniz başarıyla alındı."
                : "Bu talebiniz daha önce alınmış. Mevcut talebinize yönlendirildiniz.");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePropertyRequest(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _propertyRequestRepository.DeletePropertyRequestAsync(id);
            return Ok("Başarıyla silindi.");
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPropertyRequest(int id)
        {
            var value = await _propertyRequestRepository.GetPropertyRequestByIdAsync(id);
            if (value == null) return NotFound("İlgili kayıt bulunamadı.");
            return Ok(value);
        }

        [HttpGet("GetPropertyRequestByUserId/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetPropertyRequestByUserId(int userId)
        {
            if (!CanAccessUser(userId))
                return Forbid();

            var values = await _propertyRequestRepository.GetPropertyRequestByUserIdAsync(userId);
            return Ok(values);
        }

        [HttpPut("UpdateStatus")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            if (id <= 0 || !AdminStatuses.Contains(status))
                return BadRequest("Geçersiz talep durumu.");

            var adminId = GetCurrentUserId();
            if (!adminId.HasValue) return Unauthorized();
            try
            {
                await _propertyRequestRepository.UpdateProgressAsync(id, new UpdatePropertyRequestProgressDto
                {
                    Status = status,
                    CustomerMessage = status == "Rejected" ? "Talebiniz bu aşamada işleme alınamadı." : null
                }, adminId.Value, true);
                return Ok("Talep durumu güncellendi.");
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpPost("{id}/assign")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Assign(int id, AssignPropertyRequestDto dto)
        {
            var adminId = GetCurrentUserId();
            if (id <= 0 || dto.AgentId <= 0) return BadRequest("Talep ve danışman seçimi zorunludur.");
            if (!adminId.HasValue) return Unauthorized();
            try
            {
                await _propertyRequestRepository.AssignAsync(id, dto, adminId.Value);
                return Ok("Talep danışmana atandı ve taslak ilan hazırlandı.");
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

        [HttpGet("assigned-to-me")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> AssignedToMe()
        {
            var agentId = GetCurrentUserId();
            if (!agentId.HasValue) return Unauthorized();
            return Ok(await _propertyRequestRepository.GetAssignedToAgentAsync(agentId.Value));
        }

        [HttpPost("{id}/progress")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> UpdateProgress(int id, UpdatePropertyRequestProgressDto dto)
        {
            var agentId = GetCurrentUserId();
            if (id <= 0 || !AgentStatuses.Contains(dto.Status)) return BadRequest("Geçersiz süreç durumu.");
            if (!agentId.HasValue) return Unauthorized();
            try
            {
                await _propertyRequestRepository.UpdateProgressAsync(id, dto, agentId.Value, false);
                return Ok("Talep süreci güncellendi.");
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (UnauthorizedAccessException) { return Forbid(); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

        [HttpPost("{id}/submit-for-approval")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> SubmitForApproval(int id)
        {
            var agentId = GetCurrentUserId();
            if (id <= 0) return BadRequest("Geçersiz talep numarası.");
            if (!agentId.HasValue) return Unauthorized();
            try
            {
                await _propertyRequestRepository.SubmitForApprovalAsync(id, agentId.Value);
                return Ok("İlan talebi yönetici onayına gönderildi.");
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (UnauthorizedAccessException) { return Forbid(); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

        [HttpPost("{id}/cancel")]
        [Authorize(Roles = "Member")]
        public async Task<IActionResult> CancelByUser(int id)
        {
            var userId = GetCurrentUserId();
            if (id <= 0) return BadRequest("Geçersiz talep numarası.");
            if (!userId.HasValue) return Unauthorized();

            try
            {
                await _propertyRequestRepository.CancelByUserAsync(id, userId.Value);
                return Ok("Talebiniz iptal edildi.");
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (UnauthorizedAccessException) { return Forbid(); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

        private bool CanAccessUser(int userId) =>
            User.IsInRole("Admin") || GetCurrentUserId() == userId;

        private int? GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var userId) ? userId : null;
        }
    }
}
