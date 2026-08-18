namespace RealEstate_Dapper_Api.Dtos.EmployeeDtos
{
    public class ResultEmployeeDto
    {
        public int EmployeeID { get; set; }
        public string  Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Mail { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool Status { get; set;}
        public int ListingCount { get; set; }
        public bool InvitationPending { get; set; }
        public DateTime? InvitationExpiresAtUtc { get; set; }


    }
}
