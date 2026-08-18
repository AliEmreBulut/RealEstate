
using RealEstate_Dapper_Api.Dtos.EmployeeDtos;

namespace RealEstate_Dapper_Api.Repositories.EmployeeRepository
{
    public interface IEmployeeRepository
    {
        Task<List<ResultEmployeeDto>> GetAllEmployeeAsync();
        Task<List<ResultEmployeeDto>> GetAllEmployeeForAdminAsync();
        Task<EmployeeInvitationResultDto> CreateEmployee(CreateEmployeeDto EmployeeDto);
        Task<EmployeeInvitationResultDto> RenewInvitationAsync(int id);
        Task AcceptInvitationAsync(AcceptEmployeeInvitationDto dto);
        Task<EmployeeLifecycleResultDto> DeactivateEmployeeAsync(int id, DeactivateEmployeeDto dto, int changedByUserId);
        Task<EmployeeLifecycleResultDto> ReactivateEmployeeAsync(int id, string? reason, int changedByUserId);
        Task UpdateEmployee(UpdateEmployeeDto updateEmployeeDto);
        Task<GetByIdEmployeeDto?> GetEmployee(int id);
    }
}
