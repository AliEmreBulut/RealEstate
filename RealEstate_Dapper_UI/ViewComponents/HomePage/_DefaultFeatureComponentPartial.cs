using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.CategoryDtos;
using RealEstate_Dapper_UI.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultFeatureComponentPartial:ViewComponent
    {
        private readonly IApiService _apiService;

        public _DefaultFeatureComponentPartial(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _apiService.GetAsync<List<ResultCategoryDto>>("Categories");
            var cities = await _apiService.GetAsync<List<string>>("Products/GetAllCities");

            ViewBag.Categories = (categories ?? new List<ResultCategoryDto>())
                .Select(x => new SelectListItem
                {
                    Text = x.CategoryName,
                    Value = x.CategoryID.ToString()
                }).ToList();

            ViewBag.Cities = (cities ?? new List<string>())
                .Select(x => new SelectListItem
                {
                    Text = x,
                    Value = x
                }).ToList();

            return View();
        }
    }
}
