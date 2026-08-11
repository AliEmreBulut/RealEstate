using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        public PropertyController(IApiService apiService)
        {
            _apiService = apiService;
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
                var employeeListings = await _apiService.GetAsync<List<ResultProductListWithCategoryDto>>($"Products/ProductAdvertListByEmployee?id={values.EmployeeID}");
                
                // Exclude current property from other listings
                if (employeeListings != null)
                {
                    employeeListings = employeeListings.Where(x => x.ProductID != id).Take(4).ToList();
                }
                
                ViewBag.EmployeeListings = employeeListings;

                return View(values);
            }
            return RedirectToAction("Index", "Default");
        }

        [HttpGet("Property/PropertyListWithSearch")]
        public async Task<IActionResult> PropertyListWithSearch(string searchKeyValue = "", int propertyCategoryId = 0, string city = "", int page = 1)
        {
            if (page < 1) return RedirectToAction("PropertyListWithSearch", new { searchKeyValue, propertyCategoryId, city, page = 1 });

            try
            {
                var values = await _apiService.GetAsync<PagedResult<ResultProductListWithCategoryDto>>($"Products/ResultProductWithSearchList?searchKeyValue={searchKeyValue}&propertyCategoryId={propertyCategoryId}&city={city}&page={page}&pageSize=9");
                
                if (values != null && page > values.TotalPages && values.TotalPages > 0)
                {
                    return RedirectToAction("PropertyListWithSearch", new { searchKeyValue, propertyCategoryId, city, page = values.TotalPages });
                }
                
                ViewBag.searchKeyValue = searchKeyValue;
                ViewBag.propertyCategoryId = propertyCategoryId;
                ViewBag.city = city;

                return View(values ?? new PagedResult<ResultProductListWithCategoryDto>());
            }
            catch (Exception)
            {
                // Hata durumunda bos liste donsun
            }
            
            ViewBag.searchKeyValue = searchKeyValue;
            ViewBag.propertyCategoryId = propertyCategoryId;
            ViewBag.city = city;
            
            return View(new PagedResult<ResultProductListWithCategoryDto>());
        }

        [HttpGet]
        public async Task<IActionResult> CreatePropertyRequest()
        {
            var categories = await _apiService.GetAsync<List<ResultCategoryDto>>("Categories");
            if (categories != null)
            {
                ViewBag.v = categories.Select(x => new SelectListItem
                {
                    Text = x.CategoryName,
                    Value = x.CategoryID.ToString()
                }).ToList();
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreatePropertyRequest(CreatePropertyRequestDto createPropertyRequestDto)
        {
            try
            {
                var result = await _apiService.PostAsync("PropertyRequests", createPropertyRequestDto);

                if (result)
                {
                    TempData["success"] = "Talebiniz basariyla alindi. Danismanlarimiz en kisa surede sizinle iletisime gececektir.";
                    return RedirectToAction("Index", "Default");
                }
                
                ViewBag.ErrorMessage = "Talebiniz gonderilirken bir hata olustu. Lutfen tekrar deneyin.";
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Baglanti hatasi: {ex.Message}";
            }
            
            return View();
        }
    }
}
