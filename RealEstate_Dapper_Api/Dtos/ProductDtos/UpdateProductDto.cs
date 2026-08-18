namespace RealEstate_Dapper_Api.Dtos.ProductDtos
{
    public class UpdateProductDto : ProductDetailsInputDto
    {
        public int ProductID { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public int? AppUserId { get; set; }
        public string CoverImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public string? Location { get; set; }
        public bool DealOfTheDay { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }

        public string? PortfolioNo { get; set; }
        public List<string>? Images { get; set; }
    }
}
