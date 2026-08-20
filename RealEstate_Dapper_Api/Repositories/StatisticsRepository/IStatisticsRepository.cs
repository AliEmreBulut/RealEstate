using RealEstate_Dapper_Api.Dtos.StatisticsDtos;

namespace RealEstate_Dapper_Api.Repositories.StatisticsRepository
{
    public interface IStatisticsRepository
    {
        Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
        Task<int> CategoryCount();
        Task<int> ActiveCategoryCount();
        Task<int> PassiveCategoryCount();
        Task<int> ProductCount();
        Task<int> ApartmentCount();
        Task<string> EmployeeNameByMaxProductCount();
        Task<string> CategoryNameByMaxProductCount();
        Task<decimal> AverageProductPriceByRent();
        Task<decimal> AverageProductPriceBySale();
        Task<string> CityNameByMaxProductCount();
        Task<int> DifferentCityCount();
        Task<decimal> LastProductPrice();
        Task<string> NewestBuildingYear();
        Task<string> OldestBuildingYear();
        Task<int> AverageRoomCount();
        Task<int> ActiveEmployeeCount();
        

    }
}
