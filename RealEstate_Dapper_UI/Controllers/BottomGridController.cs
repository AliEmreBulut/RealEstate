using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.BottomGridDtos;
using System.Text;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BottomGridController : Controller
    {
        private readonly IApiService _apiService;
        private readonly ILogger<BottomGridController> _logger;

        public BottomGridController(IApiService apiService, ILogger<BottomGridController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultBottomGridDto>>("BottomGrids");
                return View(values ?? new List<ResultBottomGridDto>());
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Alt grid listesi alinamadi; sayfa bos liste ile aciliyor.");
            }
            return View(new List<ResultBottomGridDto>());
        }
        [HttpGet]
        public IActionResult CreateBottomGrid()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateBottomGrid(CreateBottomGridDto createBottomGridDto)
        {
            if (!ModelState.IsValid) return View(createBottomGridDto);
            var isSuccess = await _apiService.PostAsync("BottomGrids", createBottomGridDto);
            if (isSuccess)
            {
                TempData["success"] = "Alt Grid bilgisi başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Ekleme işlemi sırasında bir hata oluştu.";
            return View(createBottomGridDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBottomGrid(int id)
        {
            try
            {
                var isSuccess = await _apiService.DeleteAsync($"BottomGrids/{id}");
                if (isSuccess)
                {
                    TempData["success"] = "Kayıt başarıyla silindi.";
                }
                else
                {
                    TempData["error"] = "Silme işlemi sırasında bir hata oluştu.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Alt grid kaydi silinemedi. BottomGridId: {BottomGridId}", id);
                TempData["error"] = "Silme işlemi sırasında hata oluştu: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateBottomGrid(int id)
        {
            var values = await _apiService.GetAsync<UpdateBottomGridDto>($"BottomGrids/{id}");
            if (values != null)
            {
                return View(values);
            }
            TempData["error"] = "Kayıt detayları alınamadı.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBottomGrid(UpdateBottomGridDto updateBottomGridDto)
        {
            if (!ModelState.IsValid) return View(updateBottomGridDto);
            var isSuccess = await _apiService.PutAsync("BottomGrids", updateBottomGridDto);
            if (isSuccess)
            {
                TempData["success"] = "Alt Grid bilgisi başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Güncelleme işlemi sırasında bir hata oluştu.";
            return View(updateBottomGridDto);
        }
    }
}






