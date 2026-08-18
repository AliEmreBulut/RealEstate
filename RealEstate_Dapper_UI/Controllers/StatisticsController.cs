using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using System.Globalization;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StatisticsController : Controller
    {
        private readonly IApiService _apiService;

        public StatisticsController(IApiService apiService)
        {
            _apiService = apiService;
        }

        private async Task<string> GetIntStatAsync(string endpoint)
        {
            var value = await _apiService.GetAsync<int>($"Statistics/{endpoint}");
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private async Task<string> GetDecimalStatAsync(string endpoint)
        {
            var value = await _apiService.GetAsync<decimal>($"Statistics/{endpoint}");
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private async Task<string> GetStringStatAsync(string endpoint, string fallback = "Yok")
        {
            var value = await _apiService.GetAsync<string>($"Statistics/{endpoint}");
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        private string FormatPrice(string priceStr)
        {
            if (decimal.TryParse(priceStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
            {
                return price.ToString("N0") + " ₺";
            }
            return priceStr;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.activeCategoryCount = await GetIntStatAsync("ActiveCategoryCount");
            ViewBag.activeEmployeeCount = await GetIntStatAsync("ActiveEmployeeCount");
            ViewBag.averageProductPriceByRent = FormatPrice(await GetDecimalStatAsync("AverageProductPriceByRent"));
            ViewBag.averageProductPriceBySale = FormatPrice(await GetDecimalStatAsync("AverageProductPriceBySale"));
            ViewBag.averageRoomCount = await GetIntStatAsync("AverageRoomCount");
            ViewBag.categoryNameByMaxProductCount = await GetStringStatAsync("CategoryNameByMaxProductCount");
            ViewBag.cityNameByMaxProductCount = await GetStringStatAsync("CityNameByMaxProductCount");
            ViewBag.defferentCityCount = await GetIntStatAsync("DefferentCityCount");
            ViewBag.employeeNameByMaxProductCount = await GetStringStatAsync("EmployeeNameByMaxProductCount");
            ViewBag.lastProductPrice = FormatPrice(await GetDecimalStatAsync("LastProductPrice"));
            ViewBag.newestBuildingYear = await GetStringStatAsync("NewestBuildingYear", "-");
            ViewBag.oldestBuildingYear = await GetStringStatAsync("OldestBuildingYear", "-");
            ViewBag.passiveCategoryCount = await GetIntStatAsync("PassiveCategoryCount");
            ViewBag.productCount = await GetIntStatAsync("ProductCount");

            return View();
        }
    }
}
