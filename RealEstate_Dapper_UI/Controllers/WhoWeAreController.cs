using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.EmployeeDtos;
using RealEstate_Dapper_UI.Dtos.WhoWeAreDtos;
using System.Text;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class WhoWeAreController : Controller
    {
        IApiService _apiService;

        public WhoWeAreController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultWhoWeAreDetailDto>>("WhoWeAreDetail");
                return View(values ?? new List<ResultWhoWeAreDetailDto>());
            }
            catch (Exception)
            {
                // API'ye baðlanýlamadýðýnda sayfa yine de açýlsýn
            }
            return View(new List<ResultWhoWeAreDetailDto>());
        }
        [HttpGet]
        public IActionResult CreateWhoWeAreDetail()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateWhoWeAreDetail(CreateWhoWeAreDetailDto createWhoWeAreDetailDto)
        {
            if (!ModelState.IsValid) return View(createWhoWeAreDetailDto);
            var isSuccess = await _apiService.PostAsync("WhoWeAreDetail", createWhoWeAreDetailDto);
            if (isSuccess)
            {
                TempData["success"] = "Ýþlem baþarýyla gerçekleþtirildi.";
                return RedirectToAction("Index");
            }

            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> DeleteWhoWeAreDetail(int id)
        {
            if (!ModelState.IsValid) return View(id);
            var isSuccess = await _apiService.DeleteAsync($"WhoWeAreDetail/{id}");
            if (isSuccess)
            {
                TempData["success"] = "Ýþlem baþarýyla gerçekleþtirildi.";
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> UpdateWhoWeAreDetail(int id)
        {
            var values = await _apiService.GetAsync<UpdateWhoWeAreDto>($"WhoWeAreDetail/{id}");
            if (values != null)
            {
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateWhoWeAreDetail(UpdateWhoWeAreDto updateWhoWeAreDto)
        {
            if (!ModelState.IsValid) return View(updateWhoWeAreDto);
            var isSuccess = await _apiService.PutAsync("WhoWeAreDetail", updateWhoWeAreDto);
            if (isSuccess)
            {
                TempData["success"] = "Ýþlem baþarýyla gerçekleþtirildi.";
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}









