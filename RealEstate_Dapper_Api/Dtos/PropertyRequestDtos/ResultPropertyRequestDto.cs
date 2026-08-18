namespace RealEstate_Dapper_Api.Dtos.PropertyRequestDtos
{
    public class ResultPropertyRequestDto
    {
        public int PropertyRequestId { get; set; }
        public string NameSurname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public int? AppUserId { get; set; }
        public int? AssignedAgentId { get; set; }
        public string? AssignedAgentName { get; set; }
        public string? AssignedAgentTitle { get; set; }
        public string? AssignedAgentPhone { get; set; }
        public string? AssignedAgentImageUrl { get; set; }
        public DateTime? AssignedAt { get; set; }
        public int? ConvertedProductId { get; set; }
        public DateTime? LastStatusAt { get; set; }
        public List<PropertyRequestStatusHistoryDto> StatusHistory { get; set; } = new();
    }
}
