using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultHomePageProductList:ViewComponent
    {
        private readonly IApiService _apiService;
        private readonly ILogger<_DefaultHomePageProductList> _logger;

        public _DefaultHomePageProductList(
            IApiService apiService,
            ILogger<_DefaultHomePageProductList> logger)
        {
            _apiService = apiService;
            _logger = logger;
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
            catch (Exception exception)
            {
                _logger.LogError(exception, "Ana sayfa ilan karuseli yuklenemedi; bos liste gosteriliyor.");
            }
            return View(new List<ResultProductListWithCategoryDto>());
        }
    }
}
