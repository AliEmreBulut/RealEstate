using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.PopularLocationDtos;
using System.Text;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PopularLocationController : Controller
    {
        private readonly IApiService _apiService;
        private readonly ILogger<PopularLocationController> _logger;

        public PopularLocationController(IApiService apiService, ILogger<PopularLocationController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultPopularLocationDto>>("PopularLocation");
                return View(values ?? new List<ResultPopularLocationDto>());
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Populer lokasyon listesi alinamadi; sayfa bos liste ile aciliyor.");
            }
            return View(new List<ResultPopularLocationDto>());
        }
        [HttpGet]
        public IActionResult CreatePopularLocation()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreatePopularLocation(CreatePopularLocationDto createPopularLocationDto)
        {
            if (!ModelState.IsValid) return View(createPopularLocationDto);
            var isSuccess = await _apiService.PostAsync("PopularLocation", createPopularLocationDto);
            if (isSuccess)
            {
                TempData["success"] = "Lokasyon başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Lokasyon eklenirken bir hata oluştu.";
            return View(createPopularLocationDto);
        }
        [HttpPost]
        public async Task<IActionResult> DeletePopularLocation(int id)
        {
            try
            {
                var isSuccess = await _apiService.DeleteAsync($"PopularLocation/{id}");
                if (isSuccess)
                {
                    TempData["success"] = "Lokasyon başarıyla silindi.";
                }
                else
                {
                    TempData["error"] = "Lokasyon silinemedi.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Populer lokasyon silinemedi. LocationId: {LocationId}", id);
                TempData["error"] = "Silme işlemi sırasında hata oluştu: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> UpdatePopularLocation(int id)
        {
            var values = await _apiService.GetAsync<UpdatePopularLocationDto>($"PopularLocation/{id}");
            if (values != null)
            {
                return View(values);
            }
            TempData["error"] = "Lokasyon detayları alınamadı.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> UpdatePopularLocation(UpdatePopularLocationDto updatePopularLocationDto)
        {
            if (!ModelState.IsValid) return View(updatePopularLocationDto);
            var isSuccess = await _apiService.PutAsync($"PopularLocation/", updatePopularLocationDto);
            if (isSuccess)
            {
                TempData["success"] = "Lokasyon başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Lokasyon güncellenirken bir hata oluştu.";
            return View(updatePopularLocationDto);
        }
    }
}

