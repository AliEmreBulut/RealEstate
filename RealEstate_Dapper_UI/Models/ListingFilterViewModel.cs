namespace RealEstate_Dapper_UI.Models
{
    /// <summary>
    /// İlan listeleme sayfasının filtre durumunu taşır. Özellik adları,
    /// filtre formundaki query string parametreleriyle birebir eşleşir.
    /// </summary>
    public class ListingFilterViewModel
    {
        public int? CategoryId { get; set; }
        public string? Type { get; set; }
        public string? City { get; set; }
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        public int? RoomCount { get; set; }
        public int? BathCount { get; set; }
        public int? BedRoomCount { get; set; }
        public int? MinSize { get; set; }
        public int? MaxSize { get; set; }
        public string? Heating { get; set; }
        public bool? EligibleForCredit { get; set; }
        public bool? InSite { get; set; }
        public bool? MasterBathroom { get; set; }
        public bool? DressingRoom { get; set; }
        public bool? UnderfloorHeating { get; set; }
        public bool? SmartHome { get; set; }
        public int? BuiltYear { get; set; }
        public int Page { get; set; } = 1;
    }
}
