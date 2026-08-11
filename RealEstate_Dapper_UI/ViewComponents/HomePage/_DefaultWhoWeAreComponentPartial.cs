using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.ServiceDtos;
using RealEstate_Dapper_UI.Dtos.WhoWeAreDtos;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultWhoWeAreComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultWhoWeAreComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var client2 = _httpClientFactory.CreateClient("ApiClient");

                var responseMessage = await client.GetAsync("WhoWeAreDetail");
                var responseMessage2 = await client2.GetAsync("Services");

                if (responseMessage.IsSuccessStatusCode && responseMessage2.IsSuccessStatusCode)
                {
                    var jsonData= await responseMessage.Content.ReadAsStringAsync();
                    var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();

                    var value =JsonConvert.DeserializeObject<List<ResultWhoWeAreDetailDto>>(jsonData);
                    var value2 = JsonConvert.DeserializeObject<List<ResultServiceDto>>(jsonData2);

                    ViewBag.title = value?.Select(x => x.Title).FirstOrDefault() ?? "";
                    ViewBag.subTitle = value?.Select(x => x.Subtitle).FirstOrDefault() ?? "";
                    ViewBag.description1 = value?.Select(x => x.Description1).FirstOrDefault() ?? "";
                    ViewBag.description2 = value?.Select(x => x.Description2).FirstOrDefault() ?? "";
                    return View(value2 ?? new List<ResultServiceDto>());
                }
            }
            catch (Exception)
            {
            }
            ViewBag.title = "";
            ViewBag.subTitle = "";
            ViewBag.description1 = "";
            ViewBag.description2 = "";
            return View(new List<ResultServiceDto>());
        }
    }
}
