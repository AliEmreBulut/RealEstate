using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RealEstate_Dapper_UI.Dtos;
using RealEstate_Dapper_UI.Dtos.CategoryDtos;
using RealEstate_Dapper_UI.Dtos.EmployeeDtos;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Services;
using System.Security.Claims;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin,Agent")]
    public class ProductController : Controller
    {
        private readonly IApiService _apiService;

        public ProductController(IApiService apiService)
        {
            _apiService = apiService;
        }

        private async Task LoadDropdownsAsync()
        {
            try
            {
                var categories = await _apiService.GetAsync<List<ResultCategoryDto>>("Categories");
                if (categories != null)
                {
                    ViewBag.v = new SelectList(categories, "CategoryID", "CategoryName");
                }

                var employees = User.IsInRole("Admin") ? await _apiService.GetAsync<List<ResultEmployeeDto>>("Employee") : null;
                if (employees != null)
                {
                    ViewBag.v2 = new SelectList(employees, "EmployeeID", "Name");
                }
            }
            catch (Exception)
            {
                // Dropdown yükleme hatası oluşursa boş kalır
            }
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            if (User.IsInRole("Agent")) return RedirectToAction("Index", "MyAdverts", new { area = "EstateAgent" });
            if (page < 1) return RedirectToAction("Index", new { page = 1 });

            try
            {
                var values = await _apiService.GetAsync<PagedResult<ResultProductDto>>($"Products/Admin?page={page}&pageSize=10");
                
                if (values != null && page > values.TotalPages && values.TotalPages > 0)
                {
                    return RedirectToAction("Index", new { page = values.TotalPages });
                }

                return View(values ?? new PagedResult<ResultProductDto>());
            }
            catch (Exception)
            {
                // API'ye bağlanılamadığında sayfa yine de açılsın
            }
            return View(new PagedResult<ResultProductDto>());
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            await LoadDropdownsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDtos)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(createProductDtos);
            }
            
            var isAgent = User.IsInRole("Agent");
            var isSuccess = await _apiService.PostAsync(isAgent ? "Products/Mine" : "Products", createProductDtos);
            if (isSuccess)
            {
                TempData["success"] = isAgent ? "İlan taslak olarak oluşturuldu ve admin onayına gönderildi." : "İlan başarıyla eklendi.";
                return isAgent ? RedirectToAction("Index", "MyAdverts", new { area = "EstateAgent" }) : RedirectToAction("Index");
            }
            TempData["error"] = "İlan eklenirken bir hata oluştu. Lütfen alanları kontrol ediniz.";
            await LoadDropdownsAsync();
            return View(createProductDtos);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var isSuccess = await _apiService.DeleteAsync($"Products/{id}");
                if (isSuccess)
                {
                    TempData["success"] = "İlan başarıyla silindi.";
                }
                else
                {
                    TempData["error"] = "İlan silinemedi. Lütfen tekrar deneyiniz.";
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Silme işlemi sırasında hata oluştu: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetApproval(int id, bool isApproved, string? returnUrl = null)
        {
            try
            {
                var (message, error) = await _apiService.PutAsync<object, string>(
                    $"Products/{id}/approval",
                    new { isApproved });

                if (string.IsNullOrWhiteSpace(error))
                    TempData["success"] = message ?? (isApproved ? "İlan yayına alındı." : "İlan yayından kaldırıldı.");
                else
                    TempData["error"] = error;
            }
            catch (Exception ex)
            {
                TempData["error"] = $"Yayın durumu güncellenirken hata oluştu: {ex.Message}";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduct(int id)
        {
            await LoadDropdownsAsync();
            var values = await _apiService.GetAsync<UpdateProductDto>($"Products/{id}");
            if (values != null)
            {
                if (User.IsInRole("Agent"))
                {
                    var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (!int.TryParse(userIdValue, out var userId) || values.AppUserId != userId) return Forbid();
                }
                return View(values);
            }
            TempData["error"] = "İlan detayları alınamadı.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDtos)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(updateProductDtos);
            }
            
            var isAgent = User.IsInRole("Agent");
            var isSuccess = await _apiService.PutAsync(isAgent ? "Products/Mine" : "Products", updateProductDtos);
            if (isSuccess)
            {
                TempData["success"] = isAgent ? "İlan güncellendi ve admin onayına gönderildi." : "İlan başarıyla güncellendi.";
                return isAgent ? RedirectToAction("Index", "MyAdverts", new { area = "EstateAgent" }) : RedirectToAction("Index");
            }
            
            TempData["error"] = "İlan güncellenirken bir hata oluştu.";
            await LoadDropdownsAsync();
            return View(updateProductDtos);
        }
    }
}
