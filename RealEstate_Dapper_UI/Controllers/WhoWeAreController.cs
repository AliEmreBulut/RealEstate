using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.EmployeeDtos;
using RealEstate_Dapper_UI.Dtos.WhoWeAreDto;
using System.Text;

namespace RealEstate_Dapper_UI.Controllers
{
    public class WhoWeAreController : Controller
    {
        IHttpClientFactory _httpClientFactory;

        public WhoWeAreController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var responseMessage = await client.GetAsync("WhoWeAreDetail");
                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    var values = JsonConvert.DeserializeObject<List<ResultWhoWeAreDetailDto>>(jsonData);
                    return View(values ?? new List<ResultWhoWeAreDetailDto>());
                }
            }
            catch (Exception)
            {
                // API'ye bağlanılamadığında sayfa yine de açılsın
            }
            return View(new List<ResultWhoWeAreDetailDto>());
        }
        [HttpGet]
        public IActionResult CreateWhoWeAreDetail()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateWhoWeAreDetail(CreateWhoWeAreDetailDto createWhoWeAreDetailDto)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var jsonData = JsonConvert.SerializeObject(createWhoWeAreDetailDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("WhoWeAreDetail", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["success"] = "İşlem başarıyla gerçekleştirildi.";
                return RedirectToAction("Index");
            }

            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> DeleteWhoWeAreDetail(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var responseMessage = await client.DeleteAsync($"WhoWeAreDetail/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["success"] = "İşlem başarıyla gerçekleştirildi.";
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> UpdateWhoWeAreDetail(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var responseMessage = await client.GetAsync($"WhoWeAreDetail/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateWhoWeAreDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateWhoWeAreDetail(UpdateWhoWeAreDto updateWhoWeAreDto)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var jsonData = JsonConvert.SerializeObject(updateWhoWeAreDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("WhoWeAreDetail", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["success"] = "İşlem başarıyla gerçekleştirildi.";
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}


