using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_UI.Dtos.EmployeeDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminPropertyRequestController : Controller
    {
        private readonly IApiService _apiService;
        private readonly ILogger<AdminPropertyRequestController> _logger;

        public AdminPropertyRequestController(IApiService apiService, ILogger<AdminPropertyRequestController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultPropertyRequestDto>>("PropertyRequests");
                ViewBag.Agents = await _apiService.GetAsync<List<ResultEmployeeDto>>("Employee") ?? new();
                return View(values ?? new List<ResultPropertyRequestDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ilan talepleri alinamadi; sayfa bos liste ile aciliyor.");
                ViewBag.ErrorMessage = $"Talepler yüklenirken hata oluştu: {ex.Message}";
            }
            return View(new List<ResultPropertyRequestDto>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(int id, AssignPropertyRequestDto dto)
        {
            try
            {
                var (data, error) = await _apiService.PostAsync<AssignPropertyRequestDto, string>($"PropertyRequests/{id}/assign", dto);
                if (error == null) TempData["success"] = data ?? "Talep danışmana atandı.";
                else TempData["error"] = error;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ilan talebi danismana atanamadi. RequestId: {RequestId}", id);
                TempData["error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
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
                _logger.LogError(ex, "Ilan talebi silinemedi. RequestId: {RequestId}", id);
                TempData["error"] = $"Hata oluştu: {ex.Message}";
            }
            
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            try
            {
                var isSuccess = await _apiService.PutAsync<object>($"PropertyRequests/UpdateStatus?id={id}&status={status}", new { });
                if (isSuccess)
                {
                    TempData["success"] = "İlan talebi durumu başarıyla güncellendi.";
                }
                else
                {
                    TempData["error"] = "Durum güncelleme sırasında bir hata oluştu.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ilan talebi durumu guncellenemedi. RequestId: {RequestId}, Durum: {Status}", id, status);
                TempData["error"] = $"Hata oluştu: {ex.Message}";
            }
            return RedirectToAction("Index");
        }
    }
}

