using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.ProductDtos;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultHomePageProductList:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultHomePageProductList(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task <IViewComponentResult> InvokeAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var responseMessage = await client.GetAsync("Products/");
                if(responseMessage.IsSuccessStatusCode)
                {
                    var jsonData=await responseMessage.Content.ReadAsStringAsync();
                    var values = JsonConvert.DeserializeObject<List<ResultProductDtos>>(jsonData);
                    return View(values ?? new List<ResultProductDtos>());
                }
            }
            catch (Exception)
            {
            }
            return View(new List<ResultProductDtos>());
        }
    }
}
