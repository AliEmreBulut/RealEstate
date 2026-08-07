namespace RealEstate_Dapper_Api.Dtos.PropertyRequestDtos
{
    public class ResultPropertyRequestDto
    {
        public int PropertyRequestId { get; set; }
        public string NameSurname { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal? Price { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Status { get; set; }
        public DateTime RequestDate { get; set; }
    }
}
