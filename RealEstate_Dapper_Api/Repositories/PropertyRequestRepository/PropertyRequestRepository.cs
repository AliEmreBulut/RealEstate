using Dapper;
using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.PropertyRequestRepository
{
    public class PropertyRequestRepository : IPropertyRequestRepository
    {
        private readonly Context _context;

        public PropertyRequestRepository(Context context)
        {
            _context = context;
        }

        public async Task CreatePropertyRequestAsync(CreatePropertyRequestDto createPropertyRequestDto)
        {
            string query = "INSERT INTO PropertyRequest (NameSurname, Email, PhoneNumber, Title, Description, Price, City, District, CategoryID, Status, RequestDate) VALUES (@nameSurname, @email, @phoneNumber, @title, @description, @price, @city, @district, @categoryID, 'Pending', GETDATE())";
            var parameters = new DynamicParameters();
            parameters.Add("@nameSurname", createPropertyRequestDto.NameSurname);
            parameters.Add("@email", createPropertyRequestDto.Email);
            parameters.Add("@phoneNumber", createPropertyRequestDto.PhoneNumber);
            parameters.Add("@title", createPropertyRequestDto.Title);
            parameters.Add("@description", createPropertyRequestDto.Description);
            parameters.Add("@price", createPropertyRequestDto.Price);
            parameters.Add("@city", createPropertyRequestDto.City);
            parameters.Add("@district", createPropertyRequestDto.District);
            parameters.Add("@categoryID", createPropertyRequestDto.CategoryID);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeletePropertyRequestAsync(int id)
        {
            string query = "DELETE FROM PropertyRequest WHERE PropertyRequestId = @id";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultPropertyRequestDto>> GetAllPropertyRequestAsync()
        {
            string query = "SELECT pr.*, c.CategoryName FROM PropertyRequest pr INNER JOIN Category c ON pr.CategoryID = c.CategoryID";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultPropertyRequestDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetPropertyRequestByIdDto> GetPropertyRequestByIdAsync(int id)
        {
            string query = "SELECT PropertyRequestId, AppUserId, ProductId FROM PropertyRequest WHERE PropertyRequestId = @id";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            using (var connection = _context.CreateConnection())
            {
                var value = await connection.QueryFirstOrDefaultAsync<GetPropertyRequestByIdDto>(query, parameters);
                return value;
            }
        }
    }
}

