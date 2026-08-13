using Dapper;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.RegisterDtos;
using RealEstate_Dapper_Api.Models.DapperContext;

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
        public async Task<IActionResult> CreateUser(CreateRegisterDto createRegisterDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (string.IsNullOrWhiteSpace(createRegisterDto.Username) || string.IsNullOrWhiteSpace(createRegisterDto.Password))
            {
                return BadRequest("Kullanıcı adı veya şifre boş bırakılamaz.");
            }

            using (var connection = _context.CreateConnection())
            {
                string checkQuery = "SELECT COUNT(1) FROM AppUser WHERE Username = @username";
                int existingCount = await connection.ExecuteScalarAsync<int>(checkQuery, new { username = createRegisterDto.Username });
                if (existingCount > 0)
                {
                    return BadRequest("Bu kullanıcı adı zaten kullanılmaktadır.");
                }

                try
                {
                    string insertQuery = "INSERT INTO AppUser (Name, Username, Email, PhoneNumber, Password, UserRole) VALUES (@name, @username, @email, @phoneNumber, @password, 2)";
                    await connection.ExecuteAsync(insertQuery, new
                    {
                        name = createRegisterDto.Name ?? createRegisterDto.Username,
                        username = createRegisterDto.Username,
                        email = createRegisterDto.Email ?? "",
                        phoneNumber = createRegisterDto.PhoneNumber ?? "",
                        password = createRegisterDto.Password
                    });
                }
                catch
                {
                    string fallbackQuery = "INSERT INTO AppUser (Username, Password, UserRole) VALUES (@username, @password, 2)";
                    await connection.ExecuteAsync(fallbackQuery, new
                    {
                        username = createRegisterDto.Username,
                        password = createRegisterDto.Password
                    });
                }

                return Ok("Kullanıcı kaydı başarıyla oluşturuldu.");
            }
        }
    }
}
