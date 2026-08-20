using System.Globalization;
using RealEstate_Dapper_UI.Dtos.StatisticsDtos;

namespace RealEstate_Dapper_UI.Models
{
    /// <summary>
    /// Admin istatistik panelindeki kartların görüntülenmeye hazır değerleri.
    /// Tüm alanlar biçimlendirilmiş metin olarak tutulur.
    /// </summary>
    public class StatisticsViewModel
    {
        public string ActiveCategoryCount { get; set; } = string.Empty;
        public string ActiveEmployeeCount { get; set; } = string.Empty;
        public string AverageProductPriceByRent { get; set; } = string.Empty;
        public string AverageProductPriceBySale { get; set; } = string.Empty;
        public string AverageRoomCount { get; set; } = string.Empty;
        public string CategoryNameByMaxProductCount { get; set; } = string.Empty;
        public string CityNameByMaxProductCount { get; set; } = string.Empty;
        public string DifferentCityCount { get; set; } = string.Empty;
        public string EmployeeNameByMaxProductCount { get; set; } = string.Empty;
        public string LastProductPrice { get; set; } = string.Empty;
        public string NewestBuildingYear { get; set; } = string.Empty;
        public string OldestBuildingYear { get; set; } = string.Empty;
        public string PassiveCategoryCount { get; set; } = string.Empty;
        public string ProductCount { get; set; } = string.Empty;

        public static StatisticsViewModel FromDashboard(DashboardStatisticsDto stats) =>
            new()
            {
                ActiveCategoryCount = stats.ActiveCategoryCount.ToString(CultureInfo.InvariantCulture),
                ActiveEmployeeCount = stats.ActiveEmployeeCount.ToString(CultureInfo.InvariantCulture),
                AverageProductPriceByRent = stats.AverageProductPriceByRent.ToString("N0") + " ₺",
                AverageProductPriceBySale = stats.AverageProductPriceBySale.ToString("N0") + " ₺",
                AverageRoomCount = stats.AverageRoomCount.ToString(CultureInfo.InvariantCulture),
                CategoryNameByMaxProductCount = string.IsNullOrWhiteSpace(stats.CategoryNameByMaxProductCount)
                    ? "Yok"
                    : stats.CategoryNameByMaxProductCount,
                CityNameByMaxProductCount = string.IsNullOrWhiteSpace(stats.CityNameByMaxProductCount)
                    ? "Yok"
                    : stats.CityNameByMaxProductCount,
                DifferentCityCount = stats.DifferentCityCount.ToString(CultureInfo.InvariantCulture),
                EmployeeNameByMaxProductCount = string.IsNullOrWhiteSpace(stats.EmployeeNameByMaxProductCount)
                    ? "Yok"
                    : stats.EmployeeNameByMaxProductCount,
                LastProductPrice = stats.LastProductPrice.ToString("N0") + " ₺",
                NewestBuildingYear = string.IsNullOrWhiteSpace(stats.NewestBuildingYear) ? "-" : stats.NewestBuildingYear,
                OldestBuildingYear = string.IsNullOrWhiteSpace(stats.OldestBuildingYear) ? "-" : stats.OldestBuildingYear,
                PassiveCategoryCount = stats.PassiveCategoryCount.ToString(CultureInfo.InvariantCulture),
                ProductCount = stats.ProductCount.ToString(CultureInfo.InvariantCulture)
            };
    }
}
