namespace RealEstate_Dapper_UI.Dtos.ProductDtos
{
    public class ResultProductDto : ProductDetailsResultDto
    {
        public int ProductID { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price {  get; set; }
        public string City{ get; set; } = string.Empty; 
        public string District { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public string Coverimage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        //public bool DealOfTheDay {  get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }
        public int? AppUserId { get; set; }
        public string? PortfolioNo { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeImageUrl { get; set; }
    }
}
