using Dapper;
using RealEstate_Dapper_Api.Dtos.WhoWeAreDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.WhoWeAreRepository
{
    public class WhoWeAreDetailRepository : IWhoWeAreDetailRepository
    {
        private readonly Context _context;

        public WhoWeAreDetailRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateWhoWeAreDetail(CreateWhoWeAreDetailDto createWhoWeAreDetailDto)
        {
            const string query = """
                INSERT INTO WhoWeAreDetail (Title, Subtitle, Description1, Description2)
                VALUES (@title, @subtitle, @description1, @description2)
                """;

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new
            {
                title = createWhoWeAreDetailDto.Title,
                subtitle = createWhoWeAreDetailDto.Subtitle,
                description1 = createWhoWeAreDetailDto.Description1,
                description2 = createWhoWeAreDetailDto.Description2
            });
        }

        public async Task DeleteWhoWeAreDetail(int id)
        {
            const string query = "DELETE FROM WhoWeAreDetail WHERE WhoWeAreDetailID = @whoWeAreDetailID";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new { whoWeAreDetailID = id });
        }

        public async Task<List<ResultWhoWeAreDetailDto>> GetAllWhoWeAreDetailAsync()
        {
            const string query =
                "SELECT WhoWeAreDetailID, Title, Subtitle, Description1, Description2 FROM WhoWeAreDetail";

            using var connection = _context.CreateConnection();
            var values = await connection.QueryAsync<ResultWhoWeAreDetailDto>(query);
            return values.ToList();
        }

        public async Task<GetByIdWhoWeAreDetailDto?> GetWhoWeAreDetail(int id)
        {
            const string query = """
                SELECT WhoWeAreDetailID, Title, Subtitle, Description1, Description2
                FROM WhoWeAreDetail
                WHERE WhoWeAreDetailID = @whoWeAreDetailID
                """;

            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<GetByIdWhoWeAreDetailDto>(
                query,
                new { whoWeAreDetailID = id });
        }

        public async Task UpdateWhoWeAreDetail(UpdateWhoWeAreDetailDto updateWhoWeAreDetailDto)
        {
            const string query = """
                UPDATE WhoWeAreDetail
                SET Title = @title, Subtitle = @subtitle,
                    Description1 = @description1, Description2 = @description2
                WHERE WhoWeAreDetailID = @whoWeAreDetailID
                """;

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new
            {
                title = updateWhoWeAreDetailDto.Title,
                subtitle = updateWhoWeAreDetailDto.Subtitle,
                description1 = updateWhoWeAreDetailDto.Description1,
                description2 = updateWhoWeAreDetailDto.Description2,
                whoWeAreDetailID = updateWhoWeAreDetailDto.WhoWeAreDetailId
            });
        }
    }
}
