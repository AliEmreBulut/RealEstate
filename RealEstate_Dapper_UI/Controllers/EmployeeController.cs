using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.EmployeeDtos;
using System.Text;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    { 
        private readonly IApiService _apiService;

        public EmployeeController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultEmployeeDto>>("Employee");
                return View(values ?? new List<ResultEmployeeDto>());
            }
            catch (Exception)
            {
                // API'ye bağlanılamadığında sayfa yine de açılsın
            }
            return View(new List<ResultEmployeeDto>());
        }
        [HttpGet]
        public IActionResult CreateEmployee()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDto createEmployeeDto)
        {
            if (!ModelState.IsValid) return View(createEmployeeDto);
            var isSuccess = await _apiService.PostAsync("Employee", createEmployeeDto);
            if (isSuccess)
            {
                TempData["success"] = "Personel başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Personel eklenirken bir hata oluştu.";
            return View(createEmployeeDto);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var isSuccess = await _apiService.DeleteAsync($"Employee/{id}");
                if (isSuccess)
                {
                    TempData["success"] = "Personel başarıyla silindi.";
                }
                else
                {
                    TempData["error"] = "Personel silinemedi! Bağlı verileri bulunuyor olabilir.";
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Silme işlemi sırasında hata oluştu: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateEmployee(int id)
        {
            var values = await _apiService.GetAsync<UpdateEmployeeDto>($"Employee/{id}");
            if (values != null)
            {
                return View(values);
            }
            TempData["error"] = "Personel detayları alınamadı.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateEmployee(UpdateEmployeeDto updateEmployeeDto)
        {
            if (!ModelState.IsValid) return View(updateEmployeeDto);
            var isSuccess = await _apiService.PutAsync("Employee", updateEmployeeDto);
            if (isSuccess)
            {
                TempData["success"] = "Personel başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Personel güncellenirken bir hata oluştu.";
            return View(updateEmployeeDto);
        }
    }
}






