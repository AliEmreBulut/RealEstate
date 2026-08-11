using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;

namespace RealEstate_Dapper_UI.Controllers
{
    public class AdminPropertyRequestController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminPropertyRequestController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync("https://localhost:44328/api/PropertyRequests");
                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    var values = JsonConvert.DeserializeObject<List<ResultPropertyRequestDto>>(jsonData);
                    return View(values);
                }
                
                ViewBag.ErrorMessage = "Talep listesi yüklenirken bir sorun oluştu.";
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Bağlantı hatası: {ex.Message}";
            }
            return View(new List<ResultPropertyRequestDto>());
        }

        [HttpPost]
        public async Task<IActionResult> DeletePropertyRequest(int id)
        {
            if (!ModelState.IsValid) return View(id);
            try
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.DeleteAsync($"https://localhost:44328/api/PropertyRequests/{id}");
                if (responseMessage.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                TempData["error"] = "Silme işlemi sırasında bir hata oluştu.";
            }
            catch (Exception ex)
            {
                TempData["error"] = $"Bağlantı hatası: {ex.Message}";
            }
            
            return RedirectToAction("Index");
        }
    }
}



