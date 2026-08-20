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
    }
}
