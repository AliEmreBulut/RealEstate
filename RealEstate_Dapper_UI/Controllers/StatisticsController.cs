using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using System.Net.Http;
using System.Threading.Tasks;
using System;

namespace RealEstate_Dapper_UI.Controllers
{
    public class StatisticsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public StatisticsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private async Task<string> GetStatisticAsync(string endpoint)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var responseMessage = await client.GetAsync($"Statistics/{endpoint}");
                if (responseMessage.IsSuccessStatusCode)
                {
                    return await responseMessage.Content.ReadAsStringAsync();
                }
            }
            catch (Exception)
            {
            }
            return "0";
        }

        private string FormatPrice(string priceStr)
        {
            if (decimal.TryParse(priceStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
            {
                return price.ToString("N0") + " ₺";
            }
            return priceStr;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.activeCategoryCount = await GetStatisticAsync("ActiveCategoryCount");
            ViewBag.activeEmployeeCount = await GetStatisticAsync("ActiveEmployeeCount");
            ViewBag.averageProductPriceByRent = FormatPrice(await GetStatisticAsync("AverageProductPriceByRent"));
            ViewBag.averageProductPriceBySale = FormatPrice(await GetStatisticAsync("AverageProductPriceBySale"));
            ViewBag.averageRoomCount = await GetStatisticAsync("AverageRoomCount");
            ViewBag.categoryNameByMaxProductCount = await GetStatisticAsync("CategoryNameByMaxProductCount");
            ViewBag.cityNameByMaxProductCount = await GetStatisticAsync("CityNameByMaxProductCount");
            ViewBag.defferentCityCount = await GetStatisticAsync("DefferentCityCount");
            ViewBag.employeeNameByMaxProductCount = await GetStatisticAsync("EmployeeNameByMaxProductCount");
            ViewBag.lastProductPrice = FormatPrice(await GetStatisticAsync("LastProductPrice"));
            ViewBag.newestBuildingYear = await GetStatisticAsync("NewestBuildingYear");
            ViewBag.oldestBuildingYear = await GetStatisticAsync("OldestBuildingYear");
            ViewBag.passiveCategoryCount = await GetStatisticAsync("PassiveCategoryCount");
            ViewBag.productCount = await GetStatisticAsync("ProductCount");

            return View();
        }
    }
}