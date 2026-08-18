using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.BottomGridDtos;
using RealEstate_Dapper_Api.Dtos.CategoryDtos;
using RealEstate_Dapper_Api.Repositories.BottomGridRepository;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class BottomGridsController : ControllerBase
    {
        private readonly IBottomGridRepository _bottomGridRepository;

        public BottomGridsController(IBottomGridRepository bottomGridRepository)
        {
            _bottomGridRepository = bottomGridRepository;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> BottomGridList()
        {
            var values = await _bottomGridRepository.GetAllBottomGridAsync();   
            return Ok(values);
        }
        [HttpPost]
        public async Task<IActionResult> CreateBottomGrid(CreateBottomGridDto createBottomGridDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createBottomGridDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _bottomGridRepository.CreateBottomGrid(createBottomGridDto);
            return Ok("Başarıyla eklendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBottomGrid(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _bottomGridRepository.DeleteBottomGrid(id);
            return Ok("Başarıyla silindi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateBottomGrid(UpdateBottomGridDto updateBottomGridDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (updateBottomGridDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _bottomGridRepository.UpdateBottomGrid(updateBottomGridDto);
            return Ok("Başarıyla güncellendi.");
        }
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBottomGrid(int id)
        {
            var value = await _bottomGridRepository.GetBottomGrid(id);
            if (value == null) return NotFound("İlgili kayıt bulunamadı.");
            return Ok(value);
        }
    }
}

