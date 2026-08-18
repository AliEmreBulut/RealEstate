namespace RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;

public sealed class PropertyRequestStatusHistoryDto
{
    public string NewStatus { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
    public string? CustomerMessage { get; set; }
}

