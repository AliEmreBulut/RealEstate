namespace RealEstate_Dapper_Api.Dtos.ProductDtos;

public interface IProductDetailsInput
{
    int? RoomCount { get; }
    int? LivingRoomCount { get; }
    int? BathCount { get; }
    int? BedRoomCount { get; }
    int? ProductSize { get; }
    string? GarageSize { get; }
    int? BuiltYear { get; }
    string? VideoUrl { get; }
    string? Heating { get; }
    string? Floor { get; }
    int? TotalFloors { get; }
    bool? Balcony { get; }
    bool? Elevator { get; }
    bool? InSite { get; }
    bool? EligibleForCredit { get; }
    bool? MasterBathroom { get; }
    bool? DressingRoom { get; }
    bool? UnderfloorHeating { get; }
    bool? SmartHome { get; }
    string? DeedStatus { get; }
    string? StructureStatus { get; }
    int? LandArea { get; }
    string? Ada { get; }
    string? Parsel { get; }
    string? Emsal { get; }
    string? Gabari { get; }
    string? CommercialType { get; }
    string? StructureType { get; }
}
