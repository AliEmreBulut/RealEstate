using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.LoginDtos;
using RealEstate_Dapper_UI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Net.Http;
using System.Threading.Tasks;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    public class LoginController : Controller
    {
        private readonly IApiService _apiService;

        public LoginController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(CreateLoginDto createLoginDto)
        {
            var (tokenModel, errorMessage) = await _apiService.PostAsync<CreateLoginDto, JwtResponseModel>("Login", createLoginDto);

            if (tokenModel != null && tokenModel.Token != null)
            {
                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                var token = handler.ReadJwtToken(tokenModel.Token);
                var claims = token.Claims.ToList();

                claims.Add(new Claim("realestatetoken", tokenModel.Token));
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProps = new AuthenticationProperties
                {
                    ExpiresUtc = tokenModel.ExpireDate,
                    IsPersistent = true
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProps);

                var roleClaim = claims.FirstOrDefault(x => x.Type == ClaimTypes.Role);

                return roleClaim?.Value switch
                {
                    "Admin" => RedirectToAction("Index", "Statistics"),
                    "Agent" => RedirectToAction("Index", "Dashboard", new { area = "EstateAgent" }),
                    _ => RedirectToAction("Index", "Default")
                };
            }

            ViewBag.ErrorMessage = !string.IsNullOrEmpty(errorMessage) ? errorMessage : "Geçersiz kullanıcı adı veya şifre.";
            return View(createLoginDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut()
        {
            try
            {
                await _apiService.PostAsync<object, object>("Session/logout", new { });
            }
            catch
            {
                // API hatası olsa dahi yerel cookie oturumu sonlandırılmalıdır
            }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["SuccessTitle"] = "Çıkış Başarılı!";
            TempData["SuccessMessage"] = "Oturumunuz başarıyla kapatıldı.";
            return RedirectToAction("Index", "Login");
        }
    }
}
