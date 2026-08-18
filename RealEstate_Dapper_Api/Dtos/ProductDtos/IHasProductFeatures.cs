namespace RealEstate_Dapper_Api.Dtos.ProductDtos;

public interface IHasProductFeatures
{
    int? ProductSize { get; }
    int? RoomCount { get; }
    int? LivingRoomCount { get; }
    int? BathCount { get; }
    List<PropertyFeature> Features { get; set; }
}
