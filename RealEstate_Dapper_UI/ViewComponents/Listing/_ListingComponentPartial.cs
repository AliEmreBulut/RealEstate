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

                var client = _httpClientFactory.CreateClient("ApiClient");
                var responseMessage = await client.GetAsync($"Products/GetFilteredProducts{queryString}");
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
