
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;

namespace RealEstate_Dapper_Api.Repositories.EmployeeRepository
{
    public interface IEmployeeRepository
    {
        Task<List<ResultEmployeDto>> GetAllEmployeeAsync();
        Task CreateEmployee(CreateEmployeDto employeDto);
        Task DeleteEmployee(int id);
        Task UpdateEmployee(UpdateEmployeDto updateEmployeDto);
        Task<GetByIdEmployeeDto> GetEmployee(int id);
    }
}
