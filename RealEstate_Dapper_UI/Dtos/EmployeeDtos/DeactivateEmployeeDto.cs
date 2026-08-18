namespace RealEstate_Dapper_UI.Dtos.EmployeeDtos;

public sealed class DeactivateEmployeeDto
{
    public int? TargetEmployeeId { get; set; }
    public string? Reason { get; set; }
}

