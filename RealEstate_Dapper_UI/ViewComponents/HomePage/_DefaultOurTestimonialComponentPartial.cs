using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.TestimonialDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultOurTestimonialComponentPartial : ViewComponent
    {
        private readonly IApiService _apiService;
        private readonly ILogger<_DefaultOurTestimonialComponentPartial> _logger;

        public _DefaultOurTestimonialComponentPartial(
            IApiService apiService,
            ILogger<_DefaultOurTestimonialComponentPartial> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultTestimonialDto>>("Testimonial");
                if (values != null)
                {
                    return View(values);
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Referans bileseni yuklenemedi; bos liste gosteriliyor.");
            }

            return View(new List<ResultTestimonialDto>());
        }
    }
}
