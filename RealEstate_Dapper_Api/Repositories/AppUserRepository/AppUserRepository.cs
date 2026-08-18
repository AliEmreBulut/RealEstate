using Dapper;
using RealEstate_Dapper_Api.Dtos.AppUserDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Repositories.AppUserRepository
{
    public class AppUserRepository : IAppUserRepository
    {
        private readonly Context _context;

        public AppUserRepository(Context context)
        {
            _context = context;
        }

        public async Task<GetAppUserByUserIdDto?> GetAppUserByUserIdAsync(int id)
        {
            string query = "Select UserId, Username, RoleType, NameSurname, Email, PhoneNumber, ImageUrl From AppUser Where UserId=@userId";
            var parameters = new DynamicParameters();
            parameters.Add("@userId", id);
            using (var connection = _context.CreateConnection())
            {
                var value = await connection.QueryFirstOrDefaultAsync<GetAppUserByUserIdDto>(query, parameters);
                return value;
            }
        }

        public async Task<List<GetAppUserByUserIdDto>> GetAllAppUsersAsync(int? roleId = null)
        {
            string query = "Select UserId, Username, RoleType, NameSurname, Email, PhoneNumber, ImageUrl From AppUser";
            var parameters = new DynamicParameters();

            if (roleId.HasValue)
            {
                query += " Where RoleType = @roleId";
                parameters.Add("@roleId", roleId.Value);
            }

            query += " Order By UserId Desc";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<GetAppUserByUserIdDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            string query = string.IsNullOrEmpty(updateAppUserDto.Password) 
                ? "Update AppUser Set NameSurname=@nameSurname, Email=@email, PhoneNumber=@phoneNumber Where UserId=@userId"
                : "Update AppUser Set NameSurname=@nameSurname, Email=@email, PhoneNumber=@phoneNumber, Password=@password, AuthVersion=AuthVersion+1 Where UserId=@userId";

            var parameters = new DynamicParameters();
            parameters.Add("@userId", updateAppUserDto.UserId);
            parameters.Add("@nameSurname", updateAppUserDto.NameSurname);
            parameters.Add("@email", updateAppUserDto.Email);
            parameters.Add("@phoneNumber", updateAppUserDto.PhoneNumber);
            if (!string.IsNullOrEmpty(updateAppUserDto.Password))
            {
                parameters.Add("@password", BCrypt.Net.BCrypt.HashPassword(updateAppUserDto.Password));
            }

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
