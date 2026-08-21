using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.StatisticsDtos;
using RealEstate_Dapper_UI.Models;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StatisticsController : Controller
    {
        private readonly IApiService _apiService;

        public StatisticsController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var stats = await _apiService.GetAsync<DashboardStatisticsDto>("Statistics/Dashboard");
            if (stats is null)
            {
                return View(new StatisticsViewModel());
            }

            return View(StatisticsViewModel.FromDashboard(stats));
        }
    }
}
