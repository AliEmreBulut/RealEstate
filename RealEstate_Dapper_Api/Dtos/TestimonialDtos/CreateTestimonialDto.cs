namespace RealEstate_Dapper_Api.Dtos.TestimonialDtos
{
    public class CreateTestimonialDto
    {
        public string NameSurname { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}
