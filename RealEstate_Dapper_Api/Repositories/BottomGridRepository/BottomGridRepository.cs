using Dapper;
using RealEstate_Dapper_Api.Dtos.BottomGridDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.BottomGridRepository
{
    public class BottomGridRepository : IBottomGridRepository
    {
        private readonly Context _context;

        public BottomGridRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateBottomGrid(CreateBottomGridDto createBottomGridDto)
        {
            const string query = "INSERT INTO BottomGrid (Icon, Title, Description) VALUES (@icon, @title, @description)";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new
            {
                icon = createBottomGridDto.Icon,
                title = createBottomGridDto.Title,
                description = createBottomGridDto.Description
            });
        }

        public async Task DeleteBottomGrid(int id)
        {
            const string query = "DELETE FROM BottomGrid WHERE BottomGridID = @bottomGridID";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new { bottomGridID = id });
        }

        public async Task<List<ResultBottomGridDto>> GetAllBottomGridAsync()
        {
            const string query = "SELECT BottomGridID, Icon, Title, Description FROM BottomGrid";

            using var connection = _context.CreateConnection();
            var values = await connection.QueryAsync<ResultBottomGridDto>(query);
            return values.ToList();
        }

        public async Task<GetBottomGridDto?> GetBottomGrid(int id)
        {
            const string query =
                "SELECT BottomGridID, Icon, Title, Description FROM BottomGrid WHERE BottomGridID = @bottomGridID";

            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<GetBottomGridDto>(query, new { bottomGridID = id });
        }

        public async Task UpdateBottomGrid(UpdateBottomGridDto updateBottomGridDto)
        {
            const string query = """
                UPDATE BottomGrid
                SET Icon = @icon, Title = @title, Description = @description
                WHERE BottomGridID = @bottomGridID
                """;

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new
            {
                icon = updateBottomGridDto.Icon,
                title = updateBottomGridDto.Title,
                description = updateBottomGridDto.Description,
                bottomGridID = updateBottomGridDto.BottomGridID
            });
        }
    }
}
