namespace RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;

public sealed class AssignPropertyRequestDto
{
    public int AgentId { get; set; }
    public string? InternalNote { get; set; }
    public string? CustomerMessage { get; set; }
}

