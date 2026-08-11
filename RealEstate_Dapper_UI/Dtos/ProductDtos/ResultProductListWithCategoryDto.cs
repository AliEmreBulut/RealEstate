namespace RealEstate_Dapper_UI.Dtos.ProductDtos
{
    public class ResultProductListWithCategoryDto
    {
        public ResultProductListWithCategoryDto()
        {
            Features = new List<PropertyFeature>();
        }

        public int ProductID { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string CoverImage { get; set; }
        public decimal Price { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Title{ get; set; }
        public string CategoryName { get; set; }
        public string Address { get; set; }
        public string Gorev { get; set; }
        public int? BedRoomCount { get; set; }
        public int? BathCount { get; set; }
        public int? ProductSize { get; set; }
        public int? LandArea { get; set; }
        public string Name { get; set; }
        public string EmployeeImageUrl { get; set; }
        public int? RoomCount { get; set; }
        public int? LivingRoomCount { get; set; }
        public List<PropertyFeature> Features { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

