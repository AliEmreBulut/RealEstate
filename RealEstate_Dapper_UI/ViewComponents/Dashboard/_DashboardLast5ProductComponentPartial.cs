using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.ViewComponents.Dashboard
{
    public class _DashboardLast5ProductComponentPartial : ViewComponent
    {
        private readonly IApiService _apiService;
        private readonly ILogger<_DashboardLast5ProductComponentPartial> _logger;

        public _DashboardLast5ProductComponentPartial(
            IApiService apiService,
            ILogger<_DashboardLast5ProductComponentPartial> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultProductDto>>("Products/ProductListWithCategory");
                if (values != null)
                {
                    return View(values);
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Son 5 ilan bileseni yuklenemedi; bos liste gosteriliyor.");
            }

            return View(new List<ResultProductDto>());
        }
    }
}
