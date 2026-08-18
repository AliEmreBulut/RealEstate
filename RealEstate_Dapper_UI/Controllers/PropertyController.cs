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
                var employeeListings = await _apiService.GetAsync<List<ResultProductListWithCategoryDto>>($"Products/ProductAdvertsListByEmployee/{values.AppUserId ?? 0}");
                
                // Exclude current property from other listings
                if (employeeListings != null)
                {
                    employeeListings = employeeListings.Where(x => x.ProductID != id).Take(12).ToList();
                }
                
                ViewBag.EmployeeListings = employeeListings;

                // Dinamik özellikleri doldurma
                values.Features = new List<PropertyFeature>();

                // Ortak Özellikler
                if(!string.IsNullOrEmpty(values.PortfolioNo)) 
                    values.Features.Add(new PropertyFeature { Title = "Portföy No", Value = values.PortfolioNo, Icon = "fa-hashtag" });
                
                values.Features.Add(new PropertyFeature { Title = "Emlak Tipi", Value = values.CategoryName + " / " + values.Type, Icon = "fa-home" });
                
                var diff = (DateTime.Now - values.CreatedDate).Days;
                values.Features.Add(new PropertyFeature { Title = "Yayınlanma Tarihi", Value = diff == 0 ? "Bugün yayına girdi" : diff + " gündür yayında", Icon = "fa-calendar" });

                if(values.ProductSize.HasValue) 
                    values.Features.Add(new PropertyFeature { Title = "m² (Net)", Value = values.ProductSize.Value.ToString(), Icon = "fa-expand" });
                    
                if(values.BuiltYear.HasValue) 
                    values.Features.Add(new PropertyFeature { Title = "Bina Yapım Yılı", Value = values.BuiltYear.Value.ToString(), Icon = "fa-building-o" });

                if(!string.IsNullOrEmpty(values.StructureStatus)) 
                    values.Features.Add(new PropertyFeature { Title = "Yapının Durumu", Value = values.StructureStatus, Icon = "fa-check-square-o" });
                    
                if(!string.IsNullOrEmpty(values.DeedStatus)) 
                    values.Features.Add(new PropertyFeature { Title = "Tapu Durumu", Value = values.DeedStatus, Icon = "fa-file-text-o" });

                if(values.EligibleForCredit.HasValue) 
                    values.Features.Add(new PropertyFeature { Title = "Krediye Uygun", Value = values.EligibleForCredit.Value ? "Evet" : "Hayır", Icon = "fa-credit-card" });

                // Kategoriye Göre Ayrışan Özellikler
                string cat = values.CategoryName?.ToLower() ?? "";
                
                if (cat.Contains("daire") || cat.Contains("konut") || cat.Contains("villa") || cat.Contains("müstakil"))
                {
                    values.Features.Add(new PropertyFeature { Title = "Oda Sayısı", Value = (values.RoomCount ?? 0) + "+" + (values.LivingRoomCount ?? 0), Icon = "fa-bed" });
                    
                    if(values.BathCount.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Banyo Sayısı", Value = values.BathCount.Value.ToString(), Icon = "fa-bath" });
                        
                    if(!string.IsNullOrEmpty(values.Floor))
                        values.Features.Add(new PropertyFeature { Title = "Bulunduğu Kat", Value = values.Floor, Icon = "fa-level-up" });
                        
                    if(values.TotalFloors.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Kat Sayısı", Value = values.TotalFloors.Value.ToString(), Icon = "fa-building" });
                        
                    if(!string.IsNullOrEmpty(values.Heating))
                        values.Features.Add(new PropertyFeature { Title = "Isıtma", Value = values.Heating, Icon = "fa-fire" });
                        
                    if(values.Balcony.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Balkon", Value = values.Balcony.Value ? "Var" : "Yok", Icon = "fa-sun-o" });
                        
                    if(values.Elevator.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Asansör", Value = values.Elevator.Value ? "Var" : "Yok", Icon = "fa-arrow-up" });
                        
                    if(values.InSite.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Site İçerisinde", Value = values.InSite.Value ? "Evet" : "Hayır", Icon = "fa-shield" });
                        
                    if(values.MasterBathroom.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Ebeveyn Banyosu", Value = values.MasterBathroom.Value ? "Var" : "Yok", Icon = "fa-bath" });
                        
                    if(values.DressingRoom.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Giyinme Odası", Value = values.DressingRoom.Value ? "Var" : "Yok", Icon = "fa-tag" });
                        
                    if(values.UnderfloorHeating.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Yerden Isıtma", Value = values.UnderfloorHeating.Value ? "Var" : "Yok", Icon = "fa-fire" });
                        
                    if(values.SmartHome.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Akıllı Ev Sistemi", Value = values.SmartHome.Value ? "Var" : "Yok", Icon = "fa-mobile" });
                        
                    if(cat.Contains("villa") && !string.IsNullOrEmpty(values.GarageSize))
                        values.Features.Add(new PropertyFeature { Title = "Garaj", Value = values.GarageSize, Icon = "fa-car" });
                }
                else if (cat.Contains("arsa"))
                {
                    if(values.LandArea.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Arsa (m²)", Value = values.LandArea.Value.ToString(), Icon = "fa-map-o" });
                        
                    if(!string.IsNullOrEmpty(values.Ada))
                        values.Features.Add(new PropertyFeature { Title = "Ada", Value = values.Ada, Icon = "fa-map-marker" });
                        
                    if(!string.IsNullOrEmpty(values.Parsel))
                        values.Features.Add(new PropertyFeature { Title = "Parsel", Value = values.Parsel, Icon = "fa-map-pin" });
                        
                    if(!string.IsNullOrEmpty(values.Emsal))
                        values.Features.Add(new PropertyFeature { Title = "Emsal (Kaks)", Value = values.Emsal, Icon = "fa-pie-chart" });
                        
                    if(!string.IsNullOrEmpty(values.Gabari))
                        values.Features.Add(new PropertyFeature { Title = "Gabari", Value = values.Gabari, Icon = "fa-arrows-v" });
                }
                else if (cat.Contains("iş yeri") || cat.Contains("is yeri") || cat.Contains("ticari"))
                {
                    if(!string.IsNullOrEmpty(values.CommercialType))
                        values.Features.Add(new PropertyFeature { Title = "İş Yeri Tipi", Value = values.CommercialType, Icon = "fa-briefcase" });
                        
                    if(values.RoomCount.HasValue)
                        values.Features.Add(new PropertyFeature { Title = "Bölüm Sayısı", Value = values.RoomCount.Value.ToString(), Icon = "fa-th-large" });
                        
                    if(!string.IsNullOrEmpty(values.Heating))
                        values.Features.Add(new PropertyFeature { Title = "Isıtma", Value = values.Heating, Icon = "fa-fire" });
                }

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
            catch (Exception)
            {
                // Hata durumunda bos liste donsun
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
