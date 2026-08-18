using Dapper;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.RegisterDtos;
using RealEstate_Dapper_Api.Models.DapperContext;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly Context _context;

        public RegisterController(Context context)
        {
            _context = context;
        }

        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("Register")]
        public async Task<IActionResult> CreateUser(CreateRegisterDto createRegisterDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            using (var connection = _context.CreateConnection())
            {
                string checkQuery = "SELECT COUNT(1) FROM AppUser WHERE Username = @username OR Email = @email";
                int existingCount = await connection.ExecuteScalarAsync<int>(
                    checkQuery,
                    new
                    {
                        username = createRegisterDto.Username.Trim(),
                        email = createRegisterDto.Email.Trim()
                    }
                );
                if (existingCount > 0)
                {
                    return BadRequest("Bu kullanıcı adı veya e-posta adresi zaten kullanılmaktadır.");
                }

                const string insertQuery =
                    "INSERT INTO AppUser (NameSurname, Username, Email, PhoneNumber, Password, RoleType, IsActive) "
                    + "VALUES (@nameSurname, @username, @email, @phoneNumber, @password, 2, 1)";
                await connection.ExecuteAsync(insertQuery, new
                {
                    nameSurname = createRegisterDto.Name.Trim(),
                    username = createRegisterDto.Username.Trim(),
                    email = createRegisterDto.Email.Trim(),
                    phoneNumber = createRegisterDto.PhoneNumber.Trim(),
                    password = BCrypt.Net.BCrypt.HashPassword(createRegisterDto.Password)
                });

                return Ok("Kullanıcı kaydı başarıyla oluşturuldu.");
            }
        }
    }
}
