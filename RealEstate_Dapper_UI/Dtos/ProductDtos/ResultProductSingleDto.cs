namespace RealEstate_Dapper_UI.Dtos.ProductDtos
{
    public class ResultProductSingleDto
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
        public int CategoryID { get; set; }
        
        public int RoomCount { get; set; }
        public int BathCount { get; set; }
        public int BedRoomCount { get; set; }
        public int ProductSize { get; set; }
        public string GarageSize { get; set; }
        public int? BuiltYear { get; set; }
        public string Location { get; set; }
        public string VideoUrl { get; set; }

        public string CategoryName { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeTitle { get; set; }
        public string EmployeeMail { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public string EmployeeImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsApproved { get; set; }
        public int? AppUserId { get; set; }

    }
}
