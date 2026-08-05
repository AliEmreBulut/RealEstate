using Microsoft.AspNetCore.Mvc;

namespace RealEstate_Dapper_UI.ViewComponents.Dashboard
{
    
    public class _DashboardStatisticComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DashboardStatisticComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");

                #region Statistic1 - ToplamIlanSayisi
                var responseMessage1 = await client.GetAsync("Statistics/ProductCount");
                ViewBag.productCount = responseMessage1.IsSuccessStatusCode 
                    ? await responseMessage1.Content.ReadAsStringAsync() 
                    : "0";
                #endregion

                #region Statistic2 - EnBasariliPersonel
                var responseMessage2 = await client.GetAsync("Statistics/EmployeeNameByMaxProductCount");
                ViewBag.employeeNameByMaxProductCount = responseMessage2.IsSuccessStatusCode 
                    ? await responseMessage2.Content.ReadAsStringAsync() 
                    : "-";
                #endregion

                #region Statistic3 - FarkliSehirSayisi
                var responseMessage3 = await client.GetAsync("Statistics/DefferentCityCount");
                ViewBag.defferentCityCount = responseMessage3.IsSuccessStatusCode 
                    ? await responseMessage3.Content.ReadAsStringAsync() 
                    : "0";
                #endregion

                #region Statistic4 - OrtalamaKiraFiyati
                var responseMessage4 = await client.GetAsync("Statistics/AverageProductPriceByRent");
                ViewBag.averageProductPriceByRent = responseMessage4.IsSuccessStatusCode 
                    ? await responseMessage4.Content.ReadAsStringAsync() 
                    : "0";
                #endregion
            }
            catch (Exception)
            {
                ViewBag.productCount = "0";
                ViewBag.employeeNameByMaxProductCount = "-";
                ViewBag.defferentCityCount = "0";
                ViewBag.averageProductPriceByRent = "0";
            }

            return View();
        }
    }
}
