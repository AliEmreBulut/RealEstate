namespace RealEstate_Dapper_Api.Dtos.EmployeeDtos;

public sealed class AcceptEmployeeInvitationDto
{
    public string Token { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
