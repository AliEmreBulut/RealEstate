using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Models;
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

        private async Task<string> GetPriceStatAsync(string endpoint)
        {
            var value = await _apiService.GetAsync<decimal>($"Statistics/{endpoint}");
            return value.ToString("N0") + " ₺";
        }

        private async Task<string> GetStringStatAsync(string endpoint, string fallback = "Yok")
        {
            var value = await _apiService.GetAsync<string>($"Statistics/{endpoint}");
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        public async Task<IActionResult> Index()
        {
            var model = new StatisticsViewModel
            {
                ActiveCategoryCount = await GetIntStatAsync("ActiveCategoryCount"),
                ActiveEmployeeCount = await GetIntStatAsync("ActiveEmployeeCount"),
                AverageProductPriceByRent = await GetPriceStatAsync("AverageProductPriceByRent"),
                AverageProductPriceBySale = await GetPriceStatAsync("AverageProductPriceBySale"),
                AverageRoomCount = await GetIntStatAsync("AverageRoomCount"),
                CategoryNameByMaxProductCount = await GetStringStatAsync("CategoryNameByMaxProductCount"),
                CityNameByMaxProductCount = await GetStringStatAsync("CityNameByMaxProductCount"),
                // Route adi API sozlesmesinin parcasi oldugu icin "Defferent" yazimi korunuyor.
                DifferentCityCount = await GetIntStatAsync("DefferentCityCount"),
                EmployeeNameByMaxProductCount = await GetStringStatAsync("EmployeeNameByMaxProductCount"),
                LastProductPrice = await GetPriceStatAsync("LastProductPrice"),
                NewestBuildingYear = await GetStringStatAsync("NewestBuildingYear", "-"),
                OldestBuildingYear = await GetStringStatAsync("OldestBuildingYear", "-"),
                PassiveCategoryCount = await GetIntStatAsync("PassiveCategoryCount"),
                ProductCount = await GetIntStatAsync("ProductCount")
            };

            return View(model);
        }
    }
}
