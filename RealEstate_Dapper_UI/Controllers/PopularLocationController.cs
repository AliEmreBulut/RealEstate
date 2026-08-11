using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.PopularLocationDtos;
using System.Text;

namespace RealEstate_Dapper_UI.Controllers
{
    public class PopularLocationController : Controller
    {
        private readonly IApiService _apiService;

        public PopularLocationController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultPopularLocationDto>>("PopularLocation");
                return View(values ?? new List<ResultPopularLocationDto>());
            }
            catch (Exception)
            {
                // API'ye bağlanılamadığında sayfa yine de açılsın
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
                TempData["success"] = "Kayıt başarıyla eklendi.";
                return RedirectToAction("Index");
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DeletePopularLocation(int id)
        {
            if (!ModelState.IsValid) return View(id);
            var isSuccess = await _apiService.DeleteAsync($"PopularLocation/{id}");
            if (isSuccess)
            {
                TempData["success"] = "Kayıt başarıyla silindi.";
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> UpdatePopularLocation(int id)
        {
            var values = await _apiService.GetAsync<UpdatePopularLocationDto>($"PopularLocation/{id}");
            if (values != null)
            {
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdatePopularLocation(UpdatePopularLocationDto updatePopularLocationDto)
        {
            if (!ModelState.IsValid) return View(updatePopularLocationDto);
            var isSuccess = await _apiService.PutAsync($"PopularLocation/", updatePopularLocationDto);
            if (isSuccess)
            {
                TempData["success"] = "Kayıt başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}








