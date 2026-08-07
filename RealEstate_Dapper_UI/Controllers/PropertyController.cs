using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.CategoryDtos;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Dtos.ProductImageDtos;
using RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;
using System.Text;

namespace RealEstate_Dapper_UI.Controllers
{
    public class PropertyController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PropertyController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("Property/Index/{id}")]
        public async Task<IActionResult> Index(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            // Get product details
            var responseMessage = await client.GetAsync($"Products/{id}");
            if (responseMessage.IsSuccessStatusCode && responseMessage.StatusCode != System.Net.HttpStatusCode.NoContent)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<ResultProductSingleDto>(jsonData);

                if (values != null)
                {
                    // Get product images for carousel
                    var imageResponse = await client.GetAsync($"ProductImages/{id}");
                    if (imageResponse.IsSuccessStatusCode && imageResponse.StatusCode != System.Net.HttpStatusCode.NoContent)
                    {
                        var imageJson = await imageResponse.Content.ReadAsStringAsync();
                        var images = JsonConvert.DeserializeObject<List<GetProductImageByProductIdDto>>(imageJson);
                        ViewBag.Images = images;
                    }

                    return View(values);
                }
            }
            return RedirectToAction("Index", "Default");
        }

        [HttpGet]
        public async Task<IActionResult> CreatePropertyRequest()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var responseMessage = await client.GetAsync("Categories");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);
                List<SelectListItem> categoryValues = (from x in values
                                                       select new SelectListItem
                                                       {
                                                           Text = x.CategoryName,
                                                           Value = x.CategoryID.ToString()
                                                       }).ToList();
                ViewBag.v = categoryValues;
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreatePropertyRequest(CreatePropertyRequestDto createPropertyRequestDto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var jsonData = JsonConvert.SerializeObject(createPropertyRequestDto);
                StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var responseMessage = await client.PostAsync("PropertyRequests", stringContent);

                if (responseMessage.IsSuccessStatusCode)
                {
                    TempData["success"] = "Talebiniz başarıyla alındı. Danışmanlarımız en kısa sürede sizinle iletişime geçecektir.";
                    return RedirectToAction("Index", "Default");
                }
                
                ViewBag.ErrorMessage = "Talebiniz gönderilirken bir hata oluştu. Lütfen tekrar deneyin.";
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Bağlantı hatası: {ex.Message}";
            }
            
            return View();
        }
    }
}

