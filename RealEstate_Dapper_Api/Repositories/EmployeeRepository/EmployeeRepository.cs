using Dapper;
using RealEstate_Dapper_Api.Dtos.CategoryDtos;
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.EmployeeRepository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly Context _context;
        private object connection;

        public EmployeeRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateEmployee(CreateEmployeDto createEmployeDto)
        {
            string query = "Insert into Employee (Name,Title,Mail,PhoneNumber,ImageUrl,Status) values (@name,@title,@mail,@phoneNumber,@imageUrl,@status)";
            var parameters = new DynamicParameters();
            parameters.Add("@name", createEmployeDto.Name);
            parameters.Add("@title", createEmployeDto.Title);
            parameters.Add("@mail", createEmployeDto.Mail);
            parameters.Add("@phoneNumber", createEmployeDto.PhoneNumber);
            parameters.Add("@imageUrl", createEmployeDto.ImageUrl);
            parameters.Add("@status", true);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteEmployee(int id)
        {
            string query = "Update Employee Set Status=0 Where EmployeeID=@employeeID";
            var parameters = new DynamicParameters();
            parameters.Add("@employeeID", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultEmployeDto>> GetAllEmployeeAsync()
        {
            string query = "Select * From Employee";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultEmployeDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdEmployeeDto> GetEmployee(int id)
        {
            string query = "Select * From Employee Where EmployeeID=@employeeID";
            var parameters = new DynamicParameters();
            parameters.Add("EmployeeID", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdEmployeeDto>(query, parameters);
                return values;
            }         

        }

        public async Task UpdateEmployee(UpdateEmployeDto updateEmployeDto)
        {
            string query = "Update Employee  Set " +
                "Name=@name,Title=@title,Mail=@mail,PhoneNumber=@phoneNumber,ImageUrl=@imageUrl,Status=@status where " +
                "EmployeeID=@employeeId";  
            var parameters = new DynamicParameters();
            parameters.Add("@name", updateEmployeDto.Name);
            parameters.Add("@title", updateEmployeDto.Title);
            parameters.Add("@mail", updateEmployeDto.Mail);
            parameters.Add("@phoneNumber", updateEmployeDto.PhoneNumber);
            parameters.Add("@imageUrl", updateEmployeDto.ImageUrl);
            parameters.Add("@status", updateEmployeDto.Status);
            parameters.Add("@employeeId", updateEmployeDto.EmployeeID);
            using (var connection = _context.CreateConnection())

            {
                await connection.ExecuteAsync(query, parameters);
            }
        }



    }
}

