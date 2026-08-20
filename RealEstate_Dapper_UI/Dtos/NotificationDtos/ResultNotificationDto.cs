using System;

namespace RealEstate_Dapper_UI.Dtos.NotificationDtos;

public sealed class ResultNotificationDto
{
    public long NotificationId { get; set; }
    public int RecipientUserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? EntityType { get; set; }
    public int? EntityId { get; set; }
    public string ActionUrl { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? PayloadJson { get; set; }

    public string TimeAgo
    {
        get
        {
            var span = DateTime.UtcNow - CreatedAt;
            if (span.TotalMinutes < 1) return "Az önce";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} dk önce";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours} saat önce";
            if (span.TotalDays < 30) return $"{(int)span.TotalDays} gün önce";
            return CreatedAt.ToString("dd.MM.yyyy");
        }
    }

    public string IconClass => Type switch
    {
        "PropertyRequestCreated" => "fa fa-paper-plane text-primary",
        "PropertyRequestAssigned" => "fa fa-user-check text-info",
        "ProductReassigned" => "fa fa-exchange-alt text-warning",
        "PropertyRequestStatusChanged" => "fa fa-sync-alt text-success",
        "ProductPriceDropped" => "fa fa-tag text-danger",
        _ => "fa fa-bell text-secondary"
    };
}
