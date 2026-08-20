namespace RealEstate_Dapper_Api.Dtos.StatisticsDtos;

public sealed class DashboardStatisticsDto
{
    public int ActiveCategoryCount { get; set; }
    public int ActiveEmployeeCount { get; set; }
    public decimal AverageProductPriceByRent { get; set; }
    public decimal AverageProductPriceBySale { get; set; }
    public int AverageRoomCount { get; set; }
    public string CategoryNameByMaxProductCount { get; set; } = "Yok";
    public string CityNameByMaxProductCount { get; set; } = "Yok";
    public int DifferentCityCount { get; set; }
    public string EmployeeNameByMaxProductCount { get; set; } = "Yok";
    public decimal LastProductPrice { get; set; }
    public string NewestBuildingYear { get; set; } = string.Empty;
    public string OldestBuildingYear { get; set; } = string.Empty;
    public int PassiveCategoryCount { get; set; }
    public int ProductCount { get; set; }
}
