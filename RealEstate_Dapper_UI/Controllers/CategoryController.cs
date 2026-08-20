using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.CategoryDtos;
using System.Text;


using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly IApiService _apiService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(IApiService apiService, ILogger<CategoryController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultCategoryDto>>("Categories");
                return View(values ?? new List<ResultCategoryDto>());
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Kategori listesi alinamadi; sayfa bos liste ile aciliyor.");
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
                TempData["success"] = "Kategori başarıyla eklendi.";
                return RedirectToAction("Index");
            }

            TempData["error"] = "Kategori eklenirken bir hata oluştu. Lütfen alanları kontrol edin.";
            return View(createCategoryDto);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var isSuccess = await _apiService.DeleteAsync($"Categories/{id}");
                if (isSuccess)
                {
                    TempData["success"] = "Kategori başarıyla silindi.";
                }
                else
                {
                    TempData["error"] = "Kategori silinemedi! Bu kategoriye ait ilanlar bulunuyor olabilir.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kategori silinemedi. CategoryId: {CategoryId}", id);
                TempData["error"] = "Silme işlemi sırasında hata oluştu: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateCategory(int id)
        {
            var values = await _apiService.GetAsync<UpdateCategoryDto>($"Categories/{id}");
            if (values != null)
            {
                return View(values);
            }
            TempData["error"] = "Kategori bilgileri alınamadı.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid) return View(updateCategoryDto);
            
            var isSuccess = await _apiService.PutAsync("Categories", updateCategoryDto);
            if (isSuccess) 
            {
                TempData["success"] = "Kategori başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Kategori güncellenirken bir hata oluştu.";
            return View(updateCategoryDto);
        }
    }
}






