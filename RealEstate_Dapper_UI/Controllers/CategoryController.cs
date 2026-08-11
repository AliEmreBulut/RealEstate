using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.CategoryDtos;
using System.Text;


using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IApiService _apiService;

        public CategoryController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultCategoryDto>>("Categories");
                return View(values ?? new List<ResultCategoryDto>());
            }
            catch (Exception)
            {
                // API'ye bağlanılamadığında sayfa yine de açılsın
            }
            return View(new List<ResultCategoryDto>());
        }
        [HttpGet]
        public IActionResult CreateCategory() 
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            if (!ModelState.IsValid) return View(createCategoryDto);
            
            var isSuccess = await _apiService.PostAsync("Categories", createCategoryDto);
            if (isSuccess)
            {
                TempData["success"] = "Kayıt başarıyla eklendi.";
                return RedirectToAction("Index");
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            if (!ModelState.IsValid) return View(id);
            var isSuccess = await _apiService.DeleteAsync($"Categories/{id}");
            if (isSuccess)
            {
                TempData["success"] = "Kayıt başarıyla silindi.";
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> UpdateCategory(int id)
        {
            var values = await _apiService.GetAsync<UpdateCategoryDto>($"Categories/{id}");
            if (values != null)
            {
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid) return View(updateCategoryDto);
            
            var isSuccess = await _apiService.PutAsync("Categories", updateCategoryDto);
            if (isSuccess) 
            {
                TempData["success"] = "Kayıt başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}





