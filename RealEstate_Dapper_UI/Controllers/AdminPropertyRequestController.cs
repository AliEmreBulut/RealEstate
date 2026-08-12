using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    public class AdminPropertyRequestController : Controller
    {
        private readonly IApiService _apiService;

        public AdminPropertyRequestController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultPropertyRequestDto>>("PropertyRequests");
                return View(values ?? new List<ResultPropertyRequestDto>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Talepler yüklenirken hata oluştu: {ex.Message}";
            }
            return View(new List<ResultPropertyRequestDto>());
        }

        [HttpPost]
        public async Task<IActionResult> DeletePropertyRequest(int id)
        {
            try
            {
                var isSuccess = await _apiService.DeleteAsync($"PropertyRequests/{id}");
                if (isSuccess)
                {
                    TempData["success"] = "İlan talebi başarıyla silindi.";
                }
                else
                {
                    TempData["error"] = "Silme işlemi sırasında bir hata oluştu.";
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"Hata oluştu: {ex.Message}";
            }
            
            return RedirectToAction("Index");
        }
    }
}
