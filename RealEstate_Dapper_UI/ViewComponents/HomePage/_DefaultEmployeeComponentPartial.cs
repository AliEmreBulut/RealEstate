using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.EmployeeDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.ViewComponents.HomePage
{
    public class _DefaultEmployeeComponentPartial : ViewComponent
    {
        private readonly IApiService _apiService;

        public _DefaultEmployeeComponentPartial(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _apiService.GetAsync<List<ResultEmployeeDto>>("Employee");
            return View(values ?? new List<ResultEmployeeDto>());
        }
    }
}
