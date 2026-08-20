using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.PopularLocationDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultProductListExploreCitiesComponentPartial : ViewComponent
    {
        private readonly IApiService _apiService;
        private readonly ILogger<_DefaultProductListExploreCitiesComponentPartial> _logger;

        public _DefaultProductListExploreCitiesComponentPartial(
            IApiService apiService,
            ILogger<_DefaultProductListExploreCitiesComponentPartial> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultPopularLocationDto>>("PopularLocation");
                if (values != null)
                {
                    return View(values);
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Populer lokasyon bileseni yuklenemedi; bos liste gosteriliyor.");
            }

            return View(new List<ResultPopularLocationDto>());
        }
    }
}
