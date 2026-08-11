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
        
        public IActionResult Index(int page = 1)
        {
            ViewBag.Page = page;
            return View();
        }
    }
}




