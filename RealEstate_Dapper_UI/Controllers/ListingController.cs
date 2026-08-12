using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.ProductDtos;

namespace RealEstate_Dapper_UI.Controllers
{
    public class ListingController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ListingController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        public IActionResult Index(int? categoryId, string type, string city, int? minPrice, int? maxPrice, int? roomCount, int? bathCount, int? bedRoomCount, int? minSize, int? maxSize, string? heating, bool? eligibleForCredit, bool? inSite, int? builtYear, int page = 1)
        {
            ViewBag.CategoryId = categoryId;
            ViewBag.Type = type;
            ViewBag.City = city;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.RoomCount = roomCount;
            ViewBag.BathCount = bathCount;
            ViewBag.BedRoomCount = bedRoomCount;
            ViewBag.MinSize = minSize;
            ViewBag.MaxSize = maxSize;
            ViewBag.Heating = heating;
            ViewBag.EligibleForCredit = eligibleForCredit;
            ViewBag.InSite = inSite;
            ViewBag.BuiltYear = builtYear;
            ViewBag.Page = page;
            return View();
        }
    }
}




