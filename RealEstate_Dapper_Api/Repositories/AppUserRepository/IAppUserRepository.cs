using RealEstate_Dapper_Api.Dtos.AppUserDtos;

namespace RealEstate_Dapper_Api.Repositories.AppUserRepository
{
    public interface IAppUserRepository
    {
        Task<GetAppUserByUserIdDto?> GetAppUserByUserIdAsync(int id);
        Task<List<GetAppUserByUserIdDto>> GetAllAppUsersAsync(int? roleId = null);
        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);
    }
}
