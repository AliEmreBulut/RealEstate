using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Services;
using System.Security.Claims;

namespace RealEstate_Dapper_UI.Areas.EstateAgent.Controllers
{
    [Area("EstateAgent")]
    [Authorize(Roles = "Agent")]
    public class MyAdvertsController : Controller
    {
        private readonly IApiService _apiService;

        public MyAdvertsController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Index", "Login", new { area = "" });
            }

            var values = await _apiService.GetAsync<List<ResultProductAdvertListWithCategoryByEmployeeDto>>(
                "Products/Mine");

            return View(values ?? new List<ResultProductAdvertListWithCategoryByEmployeeDto>());
        }
    }
}
