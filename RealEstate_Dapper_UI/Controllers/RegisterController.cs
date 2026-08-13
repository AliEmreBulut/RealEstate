using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.RegisterDtos;
using System.Text;
using System.Text.Json;

namespace RealEstate_Dapper_UI.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RegisterController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(CreateRegisterDto createRegisterDto)
        {
            if (string.IsNullOrEmpty(createRegisterDto.Username))
            {
                createRegisterDto.Username = !string.IsNullOrEmpty(createRegisterDto.Email) ? createRegisterDto.Email : createRegisterDto.Name;
            }

            if (createRegisterDto.Password != createRegisterDto.ConfirmPassword)
            {
                ViewBag.ErrorMessage = "Şifreler birbiriyle eşleşmiyor.";
                return View(createRegisterDto);
            }

            if (!createRegisterDto.IsKvkkAccepted)
            {
                ViewBag.ErrorMessage = "Lütfen KVKK Aydınlatma Metnini kabul ediniz.";
                return View(createRegisterDto);
            }

            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(JsonSerializer.Serialize(createRegisterDto), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:44310/api/Register", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Login");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            ViewBag.ErrorMessage = !string.IsNullOrEmpty(responseBody) ? responseBody : "Kayıt işlemi sırasında bir hata oluştu.";
            return View(createRegisterDto);
        }
    }
}
