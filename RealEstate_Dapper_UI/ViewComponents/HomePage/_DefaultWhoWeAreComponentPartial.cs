using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.ServiceDtos;
using RealEstate_Dapper_UI.Dtos.WhoWeAreDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultWhoWeAreComponentPartial : ViewComponent
    {
        private readonly IApiService _apiService;
        private readonly ILogger<_DefaultWhoWeAreComponentPartial> _logger;

        public _DefaultWhoWeAreComponentPartial(
            IApiService apiService,
            ILogger<_DefaultWhoWeAreComponentPartial> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var whoWeAreDetails = await _apiService.GetAsync<List<ResultWhoWeAreDetailDto>>("WhoWeAreDetail");
                var services = await _apiService.GetAsync<List<ResultServiceDto>>("Services");

                if (whoWeAreDetails != null && services != null)
                {
                    var detail = whoWeAreDetails.FirstOrDefault();
                    ViewBag.title = detail?.Title ?? "";
                    ViewBag.subTitle = detail?.Subtitle ?? "";
                    ViewBag.description1 = detail?.Description1 ?? "";
                    ViewBag.description2 = detail?.Description2 ?? "";
                    return View(services);
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Hakkimizda bileseni yuklenemedi; bos icerik gosteriliyor.");
            }

            ViewBag.title = "";
            ViewBag.subTitle = "";
            ViewBag.description1 = "";
            ViewBag.description2 = "";
            return View(new List<ResultServiceDto>());
        }
    }
}
