using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.LoginDtos;
using RealEstate_Dapper_Api.Models.DapperContext;
using RealEstate_Dapper_Api.Tools;

namespace RealEstate_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly Context _context;

        public LoginController(Context context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SignIn(CreateLoginDto loginDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (string.IsNullOrWhiteSpace(loginDto.Username) || string.IsNullOrWhiteSpace(loginDto.Password))
            {
                return BadRequest("Kullanıcı adı veya şifre boş olamaz.");
            }

            string query = "Select UserId AS Id, Username From AppUser Where Username=@username and Password=@password";

            var parameters = new DynamicParameters();
            parameters.Add("@username", loginDto.Username);
            parameters.Add("@password", loginDto.Password);
            using (var connection = _context.CreateConnection())
            {
                
                var values = await connection.QueryFirstOrDefaultAsync<GetCheckAppUserViewModel>(query, parameters);
                if(values != null)
                {
                    var token = JwtTokenGenerator.GenerateToken(values);

                    return Ok(token);
                }
                else
                {
                    return Unauthorized();
                }

            }

        }

    }
}

