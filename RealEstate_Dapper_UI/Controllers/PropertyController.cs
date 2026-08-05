using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Dtos.ProductImageDtos;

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
    }
}
