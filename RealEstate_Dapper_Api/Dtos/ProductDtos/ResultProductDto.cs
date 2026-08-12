namespace RealEstate_Dapper_Api.Dtos.ProductDtos
{
    public class ResultProductDto
    {
        public int ProductID { get; set; }
        public string  Title { get; set; }
        public decimal Price { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string CoverImage{ get; set; }
        public string Type { get; set; }
        public string Address { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public int CategoryID { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }
        public int? AppUserId { get; set; }
        public string? PortfolioNo { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeImageUrl { get; set; }
    }
}
