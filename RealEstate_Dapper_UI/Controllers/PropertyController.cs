using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using RealEstate_Dapper_UI.Dtos.CategoryDtos;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Dtos.ProductImageDtos;
using RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_UI.Dtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    public class PropertyController : Controller
    {
        private readonly IApiService _apiService;
        private readonly IPropertyFeatureBuilder _featureBuilder;
        private readonly ILogger<PropertyController> _logger;

        public PropertyController(IApiService apiService, IPropertyFeatureBuilder featureBuilder, ILogger<PropertyController> logger)
        {
            _apiService = apiService;
            _featureBuilder = featureBuilder;
            _logger = logger;
        }

        [HttpGet("Property/Index/{id}")]
        public async Task<IActionResult> Index(int id)
        {
            // Get product details
            var values = await _apiService.GetAsync<ResultProductSingleDto>($"Products/{id}");

            if (values != null)
            {
                // Get product images for carousel
                var images = await _apiService.GetAsync<List<GetProductImageByProductIdDto>>($"ProductImages/{id}");
                ViewBag.Images = images;

                // Fetch Employee's other listings
                var employeeListings = await _apiService.GetAsync<List<ResultProductListWithCategoryDto>>($"Products/ProductAdvertsListByEmployee/{values.AppUserId ?? 0}");
                
                // Exclude current property from other listings
                if (employeeListings != null)
                {
                    employeeListings = employeeListings.Where(x => x.ProductID != id).Take(12).ToList();
                }
                
                ViewBag.EmployeeListings = employeeListings;

                values.Features = _featureBuilder.Build(values);

                return View(values);
            }
            return RedirectToAction("Index", "Default");
        }

        [HttpGet("Property/PropertyListWithSearch")]
        public async Task<IActionResult> PropertyListWithSearch(string searchKeyValue = "", int propertyCategoryId = 0, string city = "", int page = 1)
        {
            if (page < 1) return RedirectToAction("PropertyListWithSearch", new { searchKeyValue, propertyCategoryId, city, page = 1 });

            ViewBag.searchKeyValue = searchKeyValue;
            ViewBag.propertyCategoryId = propertyCategoryId;
            ViewBag.city = city;

            // En az 3 karakter kontrolü (Sahibinden / SaaS Standardı)
            if (!string.IsNullOrWhiteSpace(searchKeyValue) && searchKeyValue.Trim().Length < 3)
            {
                ViewBag.SearchWarning = "Arama yapmak için lütfen en az 3 karakter giriniz.";
                return View(new PagedResult<ResultProductListWithCategoryDto>());
            }

            try
            {
                var values = await _apiService.GetAsync<PagedResult<ResultProductListWithCategoryDto>>($"Products/ResultProductWithSearchList?searchKeyValue={Uri.EscapeDataString(searchKeyValue ?? "")}&propertyCategoryId={propertyCategoryId}&city={Uri.EscapeDataString(city ?? "")}&page={page}&pageSize=16");
                
                if (values != null && page > values.TotalPages && values.TotalPages > 0)
                {
                    return RedirectToAction("PropertyListWithSearch", new { searchKeyValue, propertyCategoryId, city, page = values.TotalPages });
                }

                return View(values ?? new PagedResult<ResultProductListWithCategoryDto>());
            }
            catch (Exception exception)
            {
                _logger.LogError(exception,
                    "Ilan arama sonuclari alinamadi; bos liste donuyor. Arama: {SearchKeyValue}, Kategori: {CategoryId}, Sehir: {City}",
                    searchKeyValue, propertyCategoryId, city);
            }
            
            return View(new PagedResult<ResultProductListWithCategoryDto>());
        }

        [HttpGet]
        [Authorize(Roles = "Member")]
        public async Task<IActionResult> CreatePropertyRequest()
        {
            await LoadPropertyRequestCategoriesAsync();
            return View(new CreatePropertyRequestDto { SubmissionKey = Guid.NewGuid() });
        }

        [HttpPost]
        [Authorize(Roles = "Member")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePropertyRequest(CreatePropertyRequestDto createPropertyRequestDto)
        {
            var userIdValue = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out var userId))
                return Challenge();

            createPropertyRequestDto.AppUserId = userId;

            if (createPropertyRequestDto.SubmissionKey == Guid.Empty)
                ModelState.AddModelError(string.Empty, "Form güvenlik anahtarı geçersiz. Lütfen sayfayı yenileyip tekrar deneyin.");

            if (!ModelState.IsValid)
            {
                await LoadPropertyRequestCategoriesAsync();
                return View(createPropertyRequestDto);
            }

            try
            {
                var (successMessage, errorMessage) = await _apiService.PostAsync<CreatePropertyRequestDto, string>(
                    "PropertyRequests",
                    createPropertyRequestDto);

                if (string.IsNullOrWhiteSpace(errorMessage))
                {
                    TempData["SuccessMessage"] = string.IsNullOrWhiteSpace(successMessage)
                        ? "Talebiniz başarıyla alındı. Durumunu bu sayfadan takip edebilirsiniz."
                        : successMessage;
                    return Redirect("/Profile/Index#v-pills-requests");
                }

                ModelState.AddModelError(string.Empty, errorMessage);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Talebiniz gönderilirken bağlantı hatası oluştu. Lütfen tekrar deneyin.");
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(string.Empty, "Talep gönderme işlemi zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }

            await LoadPropertyRequestCategoriesAsync();
            return View(createPropertyRequestDto);
        }

        private async Task LoadPropertyRequestCategoriesAsync()
        {
            var categories = await _apiService.GetAsync<List<ResultCategoryDto>>("Categories") ?? new();
            ViewBag.Categories = categories.Select(x => new SelectListItem
            {
                Text = x.CategoryName,
                Value = x.CategoryID.ToString()
            }).ToList();
        }
    }
}
