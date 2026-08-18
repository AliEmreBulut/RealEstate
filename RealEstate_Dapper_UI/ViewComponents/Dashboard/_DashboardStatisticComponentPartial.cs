using Microsoft.AspNetCore.Mvc;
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
            var productCount = await _apiService.GetAsync<int>("Statistics/ProductCount");
            ViewBag.productCount = productCount.ToString(CultureInfo.InvariantCulture);

            var employeeName = await _apiService.GetAsync<string>("Statistics/EmployeeNameByMaxProductCount");
            ViewBag.employeeNameByMaxProductCount = string.IsNullOrWhiteSpace(employeeName) ? "-" : employeeName;

            var cityCount = await _apiService.GetAsync<int>("Statistics/DefferentCityCount");
            ViewBag.defferentCityCount = cityCount.ToString(CultureInfo.InvariantCulture);

            var avgRent = await _apiService.GetAsync<decimal>("Statistics/AverageProductPriceByRent");
            ViewBag.averageProductPriceByRent = avgRent.ToString(CultureInfo.InvariantCulture);

            return View();
        }
    }
}
