using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Models;

namespace RealEstate_Dapper_UI.Controllers
{
    public class ListingController : Controller
    {
        public IActionResult Index(ListingFilterViewModel filter)
        {
            if (filter.Page < 1) filter.Page = 1;
            return View(filter);
        }
    }
}
