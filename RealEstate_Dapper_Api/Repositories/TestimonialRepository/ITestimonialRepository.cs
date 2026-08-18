using RealEstate_Dapper_Api.Dtos.PopularLocationDtos;
using RealEstate_Dapper_Api.Dtos.TestimonialDtos;

namespace RealEstate_Dapper_Api.Repositories.TestimonialRepository
{
    public interface ITestimonialRepository
    {

        Task<List<ResultTestimonialDto>> GetAllTestimonialAsync();
        Task CreateTestimonial(CreateTestimonialDto createTestimonialDto);
        Task UpdateTestimonial(UpdateTestimonialDto updateTestimonialDto);
        Task DeleteTestimonial(int id);
        Task<GetByIdTestimonialDto?> GetTestimonialById(int id);
    }
}
