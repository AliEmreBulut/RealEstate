using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.RegisterDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IApiService _apiService;

        public RegisterController(IApiService apiService)
        {
            _apiService = apiService;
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

            var isSuccess = await _apiService.PostAsync("Register", createRegisterDto);

            if (isSuccess)
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.ErrorMessage = "Kayıt işlemi sırasında bir hata oluştu. Kullanıcı adı veya e-posta kullanımda olabilir.";
            return View(createRegisterDto);
        }
    }
}
