namespace RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;

public sealed class UpdatePropertyRequestProgressDto
{
    public string Status { get; set; } = string.Empty;
    public string? CustomerMessage { get; set; }
}
