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
        private readonly IWebHostEnvironment _env;

        public ProductController(IApiService apiService, IWebHostEnvironment env)
        {
            _apiService = apiService;
            _env = env;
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

        /// <summary>
        /// Yüklenen dosyaları wwwroot/uploads/properties/ altına GUID ile kaydeder,
        /// göreli yol listesini döndürür.
        /// </summary>
        private async Task<List<string>> SaveGalleryImagesAsync(List<IFormFile>? files)
        {
            var savedPaths = new List<string>();
            if (files == null || files.Count == 0) return savedPaths;

            var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "properties");
            Directory.CreateDirectory(uploadDir);

            var allowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp" };

            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                var extension = Path.GetExtension(file.FileName);
                if (!allowedExtensions.Contains(extension)) continue;

                // Dosya boyutu kontrolü (max 10 MB)
                if (file.Length > 10 * 1024 * 1024) continue;

                var uniqueName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadDir, uniqueName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                savedPaths.Add($"/uploads/properties/{uniqueName}");
            }
            return savedPaths;
        }

        /// <summary>
        /// Tek bir dosyayı wwwroot/uploads/properties/ altına GUID ile kaydeder,
        /// göreli yolu döndürür. Geçersizse null döner.
        /// </summary>
        private async Task<string?> SaveSingleImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var allowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp" };
            var extension = Path.GetExtension(file.FileName);
            if (!allowedExtensions.Contains(extension)) return null;
            if (file.Length > 10 * 1024 * 1024) return null;

            var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "properties");
            Directory.CreateDirectory(uploadDir);

            var uniqueName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadDir, uniqueName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return $"/uploads/properties/{uniqueName}";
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
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDtos, IFormFile? CoverImageFile, List<IFormFile>? GalleryImages)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(createProductDtos);
            }

            // Kapak fotoğrafını kaydet
            var coverPath = await SaveSingleImageAsync(CoverImageFile);
            if (coverPath != null)
            {
                createProductDtos.CoverImage = coverPath;
            }

            // Galeri görsellerini kaydet
            var uploadedPaths = await SaveGalleryImagesAsync(GalleryImages);
            if (uploadedPaths.Count > 0)
            {
                createProductDtos.Images = uploadedPaths;

                if (string.IsNullOrWhiteSpace(createProductDtos.CoverImage))
                {
                    createProductDtos.CoverImage = uploadedPaths[0];
                }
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
            var isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest"
                      || Request.Headers.Accept.ToString().Contains("application/json");

            try
            {
                var (message, error) = await _apiService.PutAsync<object, string>($"Products/{id}/approval", new { isApproved });
                var text = message ?? (isApproved ? "İlan yayına alındı." : "İlan yayından kaldırıldı.");

                if (isAjax)
                    return Json(new { success = string.IsNullOrWhiteSpace(error), isApproved, message = error ?? text });

                TempData[string.IsNullOrWhiteSpace(error) ? "success" : "error"] = error ?? text;
            }
            catch (Exception ex)
            {
                var errMsg = $"Yayın durumu güncellenirken hata oluştu: {ex.Message}";
                if (isAjax) return Json(new { success = false, message = errMsg });
                TempData["error"] = errMsg;
            }

            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl)
                : RedirectToAction(nameof(Index));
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
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDtos, IFormFile? CoverImageFile, List<IFormFile>? GalleryImages, List<string>? ExistingImages)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(updateProductDtos);
            }

            // Kapak fotoğrafını kaydet
            var coverPath = await SaveSingleImageAsync(CoverImageFile);
            if (coverPath != null)
            {
                updateProductDtos.CoverImage = coverPath;
            }

            // Galeri görsellerini birleştir
            var allImages = new List<string>();

            if (ExistingImages != null)
            {
                allImages.AddRange(ExistingImages.Where(x => !string.IsNullOrWhiteSpace(x)));
            }

            var uploadedPaths = await SaveGalleryImagesAsync(GalleryImages);
            allImages.AddRange(uploadedPaths);

            updateProductDtos.Images = allImages.Count > 0 ? allImages : null;

            if (string.IsNullOrWhiteSpace(updateProductDtos.CoverImage) && allImages.Count > 0)
            {
                updateProductDtos.CoverImage = allImages[0];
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
