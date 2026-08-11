
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;
using RealEstate_Dapper_Api.Repositories.EmployeeRepository;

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
        public async Task<IActionResult> EmployeeList()
        {
            var values = await _employeeRepository.GetAllEmployeeAsync();
            return Ok(values);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDto createEmployeeDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createEmployeeDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _employeeRepository.CreateEmployee(createEmployeeDto);
            return Ok("Başarıyla eklendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            if (id <= 0) return BadRequest("Geçersiz ID değeri.");
            await _employeeRepository.DeleteEmployee(id);
            return Ok("Başarıyla silindi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee(UpdateEmployeeDto updateEmployeeDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (updateEmployeeDto == null) return BadRequest("Geçersiz veri gönderildi.");
            await _employeeRepository.UpdateEmployee(updateEmployeeDto);
            return Ok("Başarıyla güncellendi.");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var value = await _employeeRepository.GetEmployee(id);
            if (value == null) return NotFound("İlgili kayıt bulunamadı.");
            return Ok(value);
        }
    }
}

