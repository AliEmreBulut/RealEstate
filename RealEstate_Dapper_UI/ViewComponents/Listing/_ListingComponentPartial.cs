using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.ViewComponents.Listing
{
    public class _ListingComponentPartial : ViewComponent
    {
        private const int PageSize = 16;

        private readonly IApiService _apiService;
        private readonly ILogger<_ListingComponentPartial> _logger;

        public _ListingComponentPartial(
            IApiService apiService,
            ILogger<_ListingComponentPartial> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync(
            int? categoryId, 
            string type, 
            string city, 
            int? minPrice, 
            int? maxPrice, 
            int? roomCount, 
            int? bathCount, 
            int? bedRoomCount, 
            int? minSize, 
            int? maxSize, 
            string heating, 
            bool? eligibleForCredit, 
            bool? inSite, 
            bool? masterBathroom,
            bool? dressingRoom,
            bool? underfloorHeating,
            bool? smartHome,
            int? builtYear, 
            int page = 1)
        {
            try
            {
                var queryString = $"?page={page}";
                if (categoryId.HasValue) queryString += $"&categoryId={categoryId}";
                if (!string.IsNullOrEmpty(type)) queryString += $"&type={type}";
                if (!string.IsNullOrEmpty(city)) queryString += $"&city={city}";
                if (minPrice.HasValue) queryString += $"&minPrice={minPrice}";
                if (maxPrice.HasValue) queryString += $"&maxPrice={maxPrice}";
                if (roomCount.HasValue) queryString += $"&roomCount={roomCount}";
                if (bathCount.HasValue) queryString += $"&bathCount={bathCount}";
                if (bedRoomCount.HasValue) queryString += $"&bedRoomCount={bedRoomCount}";
                if (minSize.HasValue) queryString += $"&minSize={minSize}";
                if (maxSize.HasValue) queryString += $"&maxSize={maxSize}";
                if (!string.IsNullOrEmpty(heating)) queryString += $"&heating={heating}";
                if (eligibleForCredit.HasValue) queryString += $"&eligibleForCredit={eligibleForCredit}";
                if (inSite.HasValue) queryString += $"&inSite={inSite}";
                if (masterBathroom.HasValue) queryString += $"&masterBathroom={masterBathroom}";
                if (dressingRoom.HasValue) queryString += $"&dressingRoom={dressingRoom}";
                if (underfloorHeating.HasValue) queryString += $"&underfloorHeating={underfloorHeating}";
                if (smartHome.HasValue) queryString += $"&smartHome={smartHome}";
                if (builtYear.HasValue) queryString += $"&builtYear={builtYear}";

                var values = await _apiService.GetAsync<List<ResultProductListWithCategoryDto>>(
                    $"Products/GetFilteredProducts{queryString}");

                if (values != null)
                {
                    ViewBag.CurrentPage = page;
                    ViewBag.TotalPages = (int)Math.Ceiling(values.Count / (double)PageSize);

                    return View(values.Skip((page - 1) * PageSize).Take(PageSize).ToList());
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Ilan listesi bileseni yuklenemedi; bos liste gosteriliyor.");
            }

            return View(new List<ResultProductListWithCategoryDto>());
        }
    }
}
