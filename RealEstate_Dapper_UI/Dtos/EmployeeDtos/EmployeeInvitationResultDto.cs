namespace RealEstate_Dapper_UI.Dtos.EmployeeDtos;

public sealed class EmployeeInvitationResultDto
{
    public int EmployeeId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
}
