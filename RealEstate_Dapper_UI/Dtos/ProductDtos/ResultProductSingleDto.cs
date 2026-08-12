namespace RealEstate_Dapper_UI.Dtos.ProductDtos
{
    public class ResultProductSingleDto
    {
        public ResultProductSingleDto()
        {
            Features = new List<PropertyFeature>();
        }

        public int ProductID { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string CoverImage { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string Address { get; set; }
        public int CategoryID { get; set; }
        
        public int? RoomCount { get; set; }
        public int? BathCount { get; set; }
        public int? BedRoomCount { get; set; }
        public int? ProductSize { get; set; }
        public string GarageSize { get; set; }
        public int? BuiltYear { get; set; }
        public string Location { get; set; }
        public string VideoUrl { get; set; }

        public int? LivingRoomCount { get; set; }
        public List<PropertyFeature> Features { get; set; }
        
        public string CategoryName { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeTitle { get; set; }
        public string EmployeeMail { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public string EmployeeImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }
        public int? AppUserId { get; set; }
        public int EmployeeID { get; set; }

        public string? PortfolioNo { get; set; }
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
        public List<string>? Images { get; set; }
    }
}
