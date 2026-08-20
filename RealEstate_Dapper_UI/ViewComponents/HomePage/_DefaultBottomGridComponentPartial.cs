using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.BottomGridDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultBottomGridComponentPartial : ViewComponent
    {
        private readonly IApiService _apiService;
        private readonly ILogger<_DefaultBottomGridComponentPartial> _logger;

        public _DefaultBottomGridComponentPartial(
            IApiService apiService,
            ILogger<_DefaultBottomGridComponentPartial> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultBottomGridDto>>("BottomGrids");
                if (values != null)
                {
                    return View(values);
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Alt grid bileseni yuklenemedi; bos liste gosteriliyor.");
            }

            return View(new List<ResultBottomGridDto>());
        }
    }
}
