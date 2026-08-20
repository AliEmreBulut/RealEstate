using RealEstate_Dapper_Api.Dtos.LoginDtos;
using RealEstate_Dapper_Api.Dtos.RegisterDtos;

namespace RealEstate_Dapper_Api.Repositories.AuthRepository;

public interface IAuthRepository
{
    Task<AuthenticationResult> AuthenticateAsync(CreateLoginDto loginDto);

    Task<bool> RegisterMemberAsync(CreateRegisterDto createRegisterDto);
}
