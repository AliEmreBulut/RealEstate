using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.ProductDtos;

namespace RealEstate_Dapper_UI.ViewComponents.Listing
{
    public class _ListingComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _ListingComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync(int page = 1)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var responseMessage = await client.GetAsync("Products/ProductListWithFullDetails");
                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    var values = JsonConvert.DeserializeObject<List<ResultProductListWithCategoryDto>>(jsonData);
                    
                    int pageSize = 16;
                    ViewBag.CurrentPage = page;
                    ViewBag.TotalPages = (int)Math.Ceiling((values?.Count ?? 0) / (double)pageSize);
                    
                    var pagedValues = values?.Skip((page - 1) * pageSize).Take(pageSize).ToList() ?? new List<ResultProductListWithCategoryDto>();
                    
                    return View(pagedValues);
                }
            }
            catch (Exception)
            {
            }
            return View(new List<ResultProductListWithCategoryDto>());
        }
    }
}
