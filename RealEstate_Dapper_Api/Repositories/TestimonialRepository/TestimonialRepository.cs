using Dapper;
using RealEstate_Dapper_Api.Dtos.TestimonialDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.TestimonialRepository
{
    public class TestimonialRepository : ITestimonialRepository
    {
        private readonly Context _context;

        public TestimonialRepository(Context context)
        {
            _context = context;
        }

        
            public async Task<List<ResultTestimonialDto>> GetAllTestimonialAsync()
            {
                string query = "Select TestimonialID, NameSurname, Title, Comment, Status From Testimonial";
                using (var connection = _context.CreateConnection())
                {
                    var values = await connection.QueryAsync<ResultTestimonialDto>(query);
                    return values.ToList();
                }
            }
            
            public async Task CreateTestimonial(CreateTestimonialDto createTestimonialDto)
            {
                string query = "Insert into Testimonial (NameSurname, Title, Comment, Status) values (@nameSurname, @title, @comment, @status)";
                var parameters = new DynamicParameters();
                parameters.Add("@nameSurname", createTestimonialDto.NameSurname);
                parameters.Add("@title", createTestimonialDto.Title);
                parameters.Add("@comment", createTestimonialDto.Comment);
                parameters.Add("@status", createTestimonialDto.Status);
                using (var connection = _context.CreateConnection())
                {
                    await connection.ExecuteAsync(query, parameters);
                }
            }

            public async Task DeleteTestimonial(int id)
            {
                string query = "Delete From Testimonial Where TestimonialID=@testimonialID";
                var parameters = new DynamicParameters();
                parameters.Add("@testimonialID", id);
                using (var connection = _context.CreateConnection())
                {
                    await connection.ExecuteAsync(query, parameters);
                }
            }

            public async Task<GetByIdTestimonialDto?> GetTestimonialById(int id)
            {
                string query = "Select TestimonialID, NameSurname, Title, Comment, Status From Testimonial Where TestimonialID=@testimonialID";
                var parameters = new DynamicParameters();
                parameters.Add("@testimonialID", id);
                using (var connection = _context.CreateConnection())
                {
                    var value = await connection.QueryFirstOrDefaultAsync<GetByIdTestimonialDto>(query, parameters);
                    return value;
                }
            }

            public async Task UpdateTestimonial(UpdateTestimonialDto updateTestimonialDto)
            {
                string query = "Update Testimonial Set NameSurname=@nameSurname, Title=@title, Comment=@comment, Status=@status Where TestimonialID=@testimonialID";
                var parameters = new DynamicParameters();
                parameters.Add("@nameSurname", updateTestimonialDto.NameSurname);
                parameters.Add("@title", updateTestimonialDto.Title);
                parameters.Add("@comment", updateTestimonialDto.Comment);
                parameters.Add("@status", updateTestimonialDto.Status);
                parameters.Add("@testimonialID", updateTestimonialDto.TestimonialID);
                using (var connection = _context.CreateConnection())
                {
                    await connection.ExecuteAsync(query, parameters);
                }
            }
    }
}


