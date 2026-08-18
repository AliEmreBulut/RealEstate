namespace RealEstate_Dapper_Api.Dtos.EmployeeDtos;

public sealed class DeactivateEmployeeDto
{
    public int? TargetEmployeeId { get; set; }
    public string? Reason { get; set; }
}

