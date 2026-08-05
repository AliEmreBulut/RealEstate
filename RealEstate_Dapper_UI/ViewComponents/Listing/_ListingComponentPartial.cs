using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.ListingDtos;

namespace RealEstate_Dapper_UI.ViewComponents.Listing
{
    public class _ListingComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _ListingComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var responseMessage = await client.GetAsync("Listing");
                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    var values = JsonConvert.DeserializeObject<List<ResultListingDto>>(jsonData);
                    return View(values ?? new List<ResultListingDto>());
                }
            }
            catch (Exception)
            {
            }
            return View(new List<ResultListingDto>());
        }
    }
}
