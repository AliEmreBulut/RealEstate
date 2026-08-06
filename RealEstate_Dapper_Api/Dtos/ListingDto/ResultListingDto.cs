namespace RealEstate_Dapper_Api.Dtos.ListingDto
{
    public class ResultListingDto
    {
        public int ProductID { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string CoverImage { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string Address { get; set; }
        public int BedRoomCount { get; set; }
        public int BathCount { get; set; }
        public int ProductSize { get; set; }
        public string Name { get; set; }
        public string Gorev { get; set; }
    }
}

