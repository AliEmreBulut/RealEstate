using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using RealEstate_Dapper_UI.Dtos.ServiceDtos;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServiceController : Controller
    {
        private readonly IApiService _apiService;
        private readonly ILogger<ServiceController> _logger;

        public ServiceController(IApiService apiService, ILogger<ServiceController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultServiceDto>>("Services");
                return View(values ?? new List<ResultServiceDto>());
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Hizmet listesi alinamadi; sayfa bos liste ile aciliyor.");
            }
            return View(new List<ResultServiceDto>());
        }

        [HttpGet]
        public IActionResult CreateService()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateService(CreateServiceDto createServiceDto)
        {
            if (!ModelState.IsValid) return View(createServiceDto);
            createServiceDto.ServiceStatus = true; 
            var isSuccess = await _apiService.PostAsync("Services", createServiceDto);
            if (isSuccess)
            {
                TempData["success"] = "Hizmet başarıyla eklendi.";
                return RedirectToAction("Index");
            }

            TempData["error"] = "Hizmet eklenirken bir hata oluştu.";
            return View(createServiceDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteService(int id)
        {
            try
            {
                var isSuccess = await _apiService.DeleteAsync($"Services/{id}");
                if (isSuccess)
                {
                    TempData["success"] = "Hizmet başarıyla silindi.";
                }
                else
                {
                    TempData["error"] = "Hizmet silinemedi.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmet silinemedi. ServiceId: {ServiceId}", id);
                TempData["error"] = "Silme işlemi sırasında hata oluştu: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateService(int id)
        {
            var values = await _apiService.GetAsync<UpdateServiceDto>($"Services/{id}");
            if (values != null)
            {
                return View(values);
            }
            TempData["error"] = "Hizmet detayları alınamadı.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateService(UpdateServiceDto updateServiceDto)
        {
            if (!ModelState.IsValid) return View(updateServiceDto);
            var isSuccess = await _apiService.PutAsync("Services", updateServiceDto);
            if (isSuccess)
            {
                TempData["success"] = "Hizmet başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Hizmet güncellenirken bir hata oluştu.";
            return View(updateServiceDto);
        }
    }
}

