using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Repositories.StatisticsRepository;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsRepository _statisticsRepository;

        public StatisticsController(IStatisticsRepository statisticsRepository)
        {
            _statisticsRepository = statisticsRepository;
        }

        [HttpGet("Dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            return Ok(await _statisticsRepository.GetDashboardStatisticsAsync());
        }

        [HttpGet("ActiveCategoryCount")]
        public async Task<IActionResult> ActiveCategoryCount()
        {
            return Ok(await _statisticsRepository.ActiveCategoryCount());
        }
        

         [HttpGet("ActiveEmployeeCount")]
        public async Task<IActionResult> ActiveEmployeeCount()
        {
            return Ok(await _statisticsRepository.ActiveEmployeeCount());
        }


        [HttpGet("ApartmentCount")]
        public async Task<IActionResult> ApartmentCount()
        {
            return Ok(await _statisticsRepository.ApartmentCount());
        }

        [HttpGet("AverageProductPriceByRent")]
        public async Task<IActionResult> AverageProductPriceByRent()
        {
            return Ok(await _statisticsRepository.AverageProductPriceByRent());
        }

        [HttpGet("AverageProductPriceBySale")]
        public async Task<IActionResult> AverageProductPriceBySale()
        {
            return Ok(await _statisticsRepository.AverageProductPriceBySale());
        }

        [HttpGet("AverageRoomCount")]
        public async Task<IActionResult> AverageRoomCount()
        {
            return Ok(await _statisticsRepository.AverageRoomCount());
        }

        [HttpGet("CategoryNameByMaxProductCount")]
        public async Task<IActionResult> CategoryNameByMaxProductCount()
        {
            return Ok(await _statisticsRepository.CategoryNameByMaxProductCount());
        }

        [HttpGet("CityNameByMaxProductCount")]
        public async Task<IActionResult> CityNameByMaxProductCount()
        {
            return Ok(await _statisticsRepository.CityNameByMaxProductCount());
        }

        // Route adı istemci sözleşmesi olduğu için yazım hatasıyla korunur; iç adlar düzeltildi.
        [HttpGet("DefferentCityCount")]
        public async Task<IActionResult> DifferentCityCount()
        {
            return Ok(await _statisticsRepository.DifferentCityCount());
        }

        [HttpGet("EmployeeNameByMaxProductCount")]
        public async Task<IActionResult> EmployeeNameByMaxProductCount()
        {
            return Ok(await _statisticsRepository.EmployeeNameByMaxProductCount());
        }

        [HttpGet("LastProductPrice")]
        public async Task<IActionResult> LastProductPrice()
        {
            return Ok(await _statisticsRepository.LastProductPrice());
        }

        [HttpGet("NewestBuildingYear")]
        public async Task<IActionResult> NewestBuildingYear()
        {
            return Ok(await _statisticsRepository.NewestBuildingYear());
        }

        [HttpGet("OldestBuildingYear")]
        public async Task<IActionResult> OldestBuildingYear()
        {
            return Ok(await _statisticsRepository.OldestBuildingYear());
        }

        [HttpGet("PassiveCategoryCount")]
        public async Task<IActionResult> PassiveCategoryCount()
        {
            return Ok(await _statisticsRepository.PassiveCategoryCount());
        }

        [HttpGet("ProductCount")]
        public async Task<IActionResult> ProductCount()
        {
            return Ok(await _statisticsRepository.ProductCount());
        }

        [HttpGet("CategoryCount")]
        public async Task<IActionResult> CategoryCount()
        {
            return Ok(await _statisticsRepository.CategoryCount());
        }

    }
}

