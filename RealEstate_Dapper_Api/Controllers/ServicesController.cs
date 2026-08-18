
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.ServiceDtos;
using RealEstate_Dapper_Api.Repositories.ServiceRepository;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceRepository _serviceRepository;

        public ServicesController(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetServiceList()
        {
            var value =await _serviceRepository.GetAllServiceList();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateService(CreateServiceDto createServiceDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createServiceDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _serviceRepository.CreateService(createServiceDto);
            return Ok("Başarıyla eklendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _serviceRepository.DeleteService(id);
            return Ok("Başarıyla silindi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateService(UpdateServiceDto updateServiceDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (updateServiceDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _serviceRepository.UpdateService(updateServiceDto);
            return Ok("Başarıyla güncellendi.");
        }
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetService(int id)
        {
            var value = await _serviceRepository.GetService(id);
            if (value == null) return NotFound("İlgili kayıt bulunamadı.");
            return Ok(value);
        }


    }
}

