using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.StatisticsDtos;
using RealEstate_Dapper_UI.Services;
using System.Globalization;

namespace RealEstate_Dapper_UI.ViewComponents.Dashboard
{
    public class _DashboardStatisticComponentPartial : ViewComponent
    {
        private readonly IApiService _apiService;

        public _DashboardStatisticComponentPartial(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var stats = await _apiService.GetAsync<DashboardStatisticsDto>("Statistics/Dashboard");

            ViewBag.productCount = stats.ProductCount.ToString(CultureInfo.InvariantCulture);
            ViewBag.employeeNameByMaxProductCount = string.IsNullOrWhiteSpace(stats.EmployeeNameByMaxProductCount)
                ? "-"
                : stats.EmployeeNameByMaxProductCount;
            ViewBag.defferentCityCount = stats.DifferentCityCount.ToString(CultureInfo.InvariantCulture);
            ViewBag.averageProductPriceByRent = stats.AverageProductPriceByRent.ToString(CultureInfo.InvariantCulture);

            return View();
        }
    }
}
