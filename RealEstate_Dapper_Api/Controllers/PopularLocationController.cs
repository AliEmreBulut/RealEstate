using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.PopularLocationDtos;
using RealEstate_Dapper_Api.Repositories.PopularLocationRepository;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PopularLocationController : ControllerBase
    {
        private readonly IPopularLocationRepository _popularLocationRepository;

        public PopularLocationController(IPopularLocationRepository popularLocationRepository)
        {
            _popularLocationRepository = popularLocationRepository;
        }
        
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetPopularLocationList()
        {
            var value = await _popularLocationRepository.GetAllPopularLocationAsync();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePopularLocation(CreatePopularLocationDto createPopularLocationDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createPopularLocationDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _popularLocationRepository.CreatePopularLocation(createPopularLocationDto);
            return Ok("Başarıyla eklendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePopularLocation(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _popularLocationRepository.DeletePopularLocation(id);
            return Ok("Başarıyla silindi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePopularLocation(UpdatePopularLocationDto updatePopularLocationDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (updatePopularLocationDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _popularLocationRepository.UpdatePopularLocation(updatePopularLocationDto);
            return Ok("Başarıyla güncellendi.");
        }
        
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPopularLocation(int id)
        {
            var value = await _popularLocationRepository.GetPopularLocation(id);
            if (value == null) return NotFound("İlgili kayıt bulunamadı.");
            return Ok(value);
        }
    }
}

