using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Areas.EstateAgent.Models;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Areas.EstateAgent.Controllers;

[Area("EstateAgent")]
[Authorize(Roles = "Agent")]
public sealed class DashboardController : Controller
{
    private readonly IApiService _apiService;
    public DashboardController(IApiService apiService) => _apiService = apiService;

    public async Task<IActionResult> Index()
    {
        var model = new AgentDashboardViewModel();
        try
        {
            var productsTask = _apiService.GetAsync<List<ResultProductAdvertListWithCategoryByEmployeeDto>>("Products/Mine");
            var requestsTask = _apiService.GetAsync<List<ResultPropertyRequestDto>>("PropertyRequests/assigned-to-me");
            await Task.WhenAll(productsTask, requestsTask);
            model.Products = await productsTask ?? new();
            model.Requests = await requestsTask ?? new();
        }
        catch
        {
            model.ErrorMessage = "Panel verileri şu anda alınamıyor. Lütfen API bağlantısını kontrol edip yeniden deneyin.";
        }
        return View(model);
    }
}
