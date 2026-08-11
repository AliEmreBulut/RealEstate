using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_Api.Repositories.PropertyRequestRepository;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyRequestsController : ControllerBase
    {
        private readonly IPropertyRequestRepository _propertyRequestRepository;

        public PropertyRequestsController(IPropertyRequestRepository propertyRequestRepository)
        {
            _propertyRequestRepository = propertyRequestRepository;
        }

        [HttpGet]
        public async Task<IActionResult> PropertyRequestList()
        {
            var values = await _propertyRequestRepository.GetAllPropertyRequestAsync();
            return Ok(values);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePropertyRequest(CreatePropertyRequestDto createPropertyRequestDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createPropertyRequestDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _propertyRequestRepository.CreatePropertyRequestAsync(createPropertyRequestDto);
            return Ok("Başarıyla oluşturuldu.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePropertyRequest(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _propertyRequestRepository.DeletePropertyRequestAsync(id);
            return Ok("Başarıyla silindi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPropertyRequest(int id)
        {
            var value = await _propertyRequestRepository.GetPropertyRequestByIdAsync(id);
            if (value == null) return NotFound("İlgili kayıt bulunamadı.");
            return Ok(value);
        }
    }
}

