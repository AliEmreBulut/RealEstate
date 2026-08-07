namespace RealEstate_Dapper_Api.Dtos.ProductDtos
{
    public class CreateProductDto
    {
       
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string CoverImage { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public int CategoryID { get; set; }
        public string Address { get; set; }
        
        // ProductDetails fields
        public byte RoomCount { get; set; }
        public byte BathCount { get; set; }
        public byte BedRoomCount { get; set; }
        public int ProductSize { get; set; }
        public string GarageSize { get; set; }
        public int? BuiltYear { get; set; }
        public string Location { get; set; }
        public string VideoUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }
        public int? AppUserId { get; set; }

    }
}
