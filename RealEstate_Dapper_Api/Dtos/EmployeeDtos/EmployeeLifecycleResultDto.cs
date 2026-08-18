namespace RealEstate_Dapper_Api.Dtos.EmployeeDtos;

public sealed class EmployeeLifecycleResultDto
{
    public int EmployeeId { get; set; }
    public int TransferredProductCount { get; set; }
    public Guid BatchId { get; set; }
    public bool IsActive { get; set; }
}

