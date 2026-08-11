using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultHomePageProductList:ViewComponent
    {
        private readonly IApiService _apiService;

        public _DefaultHomePageProductList(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultProductListWithCategoryDto>>("Products/ProductListWithFullDetails");
                if (values != null)
                {
                    return View(values.Take(10).ToList()); // Take top 10 for carousel
                }
            }
            catch (Exception)
            {
                // Hata durumunda boş liste ile devam et
            }
            return View(new List<ResultProductListWithCategoryDto>());
        }
    }
}
