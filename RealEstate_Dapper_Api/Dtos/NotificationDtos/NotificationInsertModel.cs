namespace RealEstate_Dapper_Api.Dtos.NotificationDtos;

public sealed class NotificationInsertModel
{
    public int RecipientUserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? EntityType { get; set; }
    public int? EntityId { get; set; }
    public string ActionUrl { get; set; } = string.Empty;
    public string DeduplicationKey { get; set; } = string.Empty;
    public string? PayloadJson { get; set; }
}
