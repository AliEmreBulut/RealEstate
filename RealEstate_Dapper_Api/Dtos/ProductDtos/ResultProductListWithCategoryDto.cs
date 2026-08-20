namespace RealEstate_Dapper_Api.Dtos.ProductDtos
{
    /// <summary>
    /// Kart görünümü sözleşmesi: arama, filtre, favori, ana sayfa ve danışman portföy kartları.
    /// UI tarafındaki eşleniği ile alan alan aynı kalmalıdır (bkz. ProductDtoContractTests).
    /// </summary>
    public class ResultProductListWithCategoryDto : ProductDetailsResultDto
    {
        public int ProductID { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string AgentTitle { get; set; } = string.Empty;
        public string EmployeeImageUrl { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }
        public int? AppUserId { get; set; }
        public bool IsFavorite { get; set; }
    }
}
