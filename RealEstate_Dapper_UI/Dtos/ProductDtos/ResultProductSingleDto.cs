namespace RealEstate_Dapper_UI.Dtos.ProductDtos
{
    /// <summary>
    /// Detay görünümü sözleşmesi: tek ilan sayfası, galeri ve danışman iletişim bilgileri.
    /// API tarafındaki eşleniği GetByIdProductDto ile alan alan aynı kalmalıdır
    /// (bkz. ProductDtoContractTests).
    /// </summary>
    public class ResultProductSingleDto : ProductDetailsResultDto
    {
        public int ProductID { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        
        public string Location { get; set; } = string.Empty;
        
        public string CategoryName { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeTitle { get; set; } = string.Empty;
        public string EmployeeMail { get; set; } = string.Empty;
        public string EmployeePhoneNumber { get; set; } = string.Empty;
        public string EmployeeImageUrl { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }
        public int? AppUserId { get; set; }

        public string? PortfolioNo { get; set; }
        public List<string>? Images { get; set; }
    }
}
