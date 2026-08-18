namespace RealEstate_Dapper_UI.Dtos.ProductDtos
{
    public class CreateProductDto : ProductDetailsInputDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public int? AppUserId { get; set; }
        public string Address { get; set; } = string.Empty;
        
        public string? Location { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }

        public List<string>? Images { get; set; }
    }
}
