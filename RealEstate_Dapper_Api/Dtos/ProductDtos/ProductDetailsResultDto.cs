namespace RealEstate_Dapper_Api.Dtos.ProductDtos;

public class ProductDetailsResultDto : IHasProductFeatures
{
    public ProductDetailsResultDto()
    {
        Features = new List<PropertyFeature>();
    }

    public int? RoomCount { get; set; }
    public int? LivingRoomCount { get; set; }
    public int? BathCount { get; set; }
    public int? BedRoomCount { get; set; }
    public int? ProductSize { get; set; }
    public string? GarageSize { get; set; }
    public int? BuiltYear { get; set; }
    public string? VideoUrl { get; set; }
    public string? Heating { get; set; }
    public string? Floor { get; set; }
    public int? TotalFloors { get; set; }
    public bool? Balcony { get; set; }
    public bool? Elevator { get; set; }
    public bool? InSite { get; set; }
    public bool? EligibleForCredit { get; set; }
    public bool? MasterBathroom { get; set; }
    public bool? DressingRoom { get; set; }
    public bool? UnderfloorHeating { get; set; }
    public bool? SmartHome { get; set; }
    public string? DeedStatus { get; set; }
    public string? StructureStatus { get; set; }
    public int? LandArea { get; set; }
    public string? Ada { get; set; }
    public string? Parsel { get; set; }
    public string? Emsal { get; set; }
    public string? Gabari { get; set; }
    public string? CommercialType { get; set; }
    public string? StructureType { get; set; }
    public List<PropertyFeature> Features { get; set; }
}
