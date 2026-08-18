using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.ContactDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    public class ContactController : Controller
    {
        private readonly IApiService _apiService;

        public ContactController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new CreateContactDto());
        }

        [HttpPost]
        public async Task<IActionResult> Index(CreateContactDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            if (!await _apiService.PostAsync("Contact", dto))
            {
                ViewBag.ErrorMessage = "Mesajınız gönderilemedi. Lütfen daha sonra tekrar deneyin.";
                return View(dto);
            }

            TempData["success"] = "Mesajınız güvenli biçimde alındı.";
            return RedirectToAction(nameof(Index));
        }
    }
}
