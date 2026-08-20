using Dapper;
using RealEstate_Dapper_Api.Dtos.ServiceDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.ServiceRepository
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly Context _context;

        public ServiceRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateService(CreateServiceDto createServiceDto)
        {
            const string query = "INSERT INTO Service (ServiceName, ServiceStatus) VALUES (@serviceName, @serviceStatus)";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new
            {
                serviceName = createServiceDto.ServiceName,
                serviceStatus = true
            });
        }

        public async Task DeleteService(int id)
        {
            const string query = "DELETE FROM Service WHERE ServiceID = @serviceID";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new { serviceID = id });
        }

        public async Task<List<ResultServiceDto>> GetAllServiceList()
        {
            const string query = "SELECT ServiceID, ServiceName, ServiceStatus FROM Service";

            using var connection = _context.CreateConnection();
            var values = await connection.QueryAsync<ResultServiceDto>(query);
            return values.ToList();
        }

        public async Task<GetByIdServiceDto?> GetService(int id)
        {
            const string query =
                "SELECT ServiceID, ServiceName, ServiceStatus FROM Service WHERE ServiceID = @serviceID";

            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<GetByIdServiceDto>(query, new { serviceID = id });
        }

        public async Task UpdateService(UpdateServiceDto updateServiceDto)
        {
            const string query = """
                UPDATE Service
                SET ServiceName = @serviceName, ServiceStatus = @serviceStatus
                WHERE ServiceID = @serviceID
                """;

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new
            {
                serviceName = updateServiceDto.ServiceName,
                serviceStatus = updateServiceDto.ServiceStatus,
                serviceID = updateServiceDto.ServiceID
            });
        }
    }
}
