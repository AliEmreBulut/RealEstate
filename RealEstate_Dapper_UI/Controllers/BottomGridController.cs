using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.BottomGridDtos;
using System.Text;

namespace RealEstate_Dapper_UI.Controllers
{
    public class BottomGridController : Controller
    {
        private readonly IApiService _apiService;

        public BottomGridController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultBottomGridDto>>("BottomGrids");
                return View(values ?? new List<ResultBottomGridDto>());
            }
            catch (Exception)
            {
                // API'ye ba�lan�lamad���nda sayfa yine de a��ls�n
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
                TempData["success"] = "İşlem başarıyla gerçekleştirildi.";
                return RedirectToAction("Index");
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DeleteBottomGrid(int id)
        {
            if (!ModelState.IsValid) return View(id);
            var isSuccess = await _apiService.DeleteAsync($"BottomGrids/{id}");
            if (isSuccess)
            {
                TempData["success"] = "��lem ba�ar�yla ger�ekle�tirildi.";
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> UpdateBottomGrid(int id)
        {
            var values = await _apiService.GetAsync<UpdateBottomGridDto>($"BottomGrids/{id}");
            if (values != null)
            {
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateBottomGrid(UpdateBottomGridDto updateBottomGridDto)
        {
            if (!ModelState.IsValid) return View(updateBottomGridDto);
            var isSuccess = await _apiService.PutAsync($"BottomGrids/", updateBottomGridDto);
            if (isSuccess)
            {
                TempData["success"] = "��lem ba�ar�yla ger�ekle�tirildi.";
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}








