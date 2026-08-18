namespace RealEstate_Dapper_Api.Dtos.PropertyRequestDtos
{
    public class CreatePropertyRequestDto
    {
        public Guid SubmissionKey { get; set; }
        public string NameSurname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public int? AppUserId { get; set; }
    }
}
