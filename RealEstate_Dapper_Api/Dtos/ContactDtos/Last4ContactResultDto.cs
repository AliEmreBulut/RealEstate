namespace RealEstate_Dapper_Api.Dtos.ContactDtos
{
    public class Last4ContactResultDto
    {
        public int ContactID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty; 
        public string Message { get; set; } = string.Empty;
        public DateTime SendDate { get; set; }

    }
}
