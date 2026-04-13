using System.ComponentModel.DataAnnotations;

namespace Integration.API.Models;

public class CreateWebhookRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    [MaxLength(500)]
    public string Url { get; set; } = string.Empty;

    /// <summary>Used for HMAC-SHA256 signature. Auto-generated if omitted.</summary>
    public string? Secret { get; set; }

    /// <summary>RabbitMQ routing key patterns, e.g. ["equipment.created", "workorder.*"]</summary>
    [Required]
    public List<string> Events { get; set; } = new();

    public int MaxRetries { get; set; } = 3;
    public int RetryDelaySeconds { get; set; } = 60;

    /// <summary>Extra HTTP headers sent with every delivery.</summary>
    public Dictionary<string, string>? CustomHeaders { get; set; }
}

public class UpdateWebhookRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Url { get; set; }
    public string? Secret { get; set; }
    public List<string>? Events { get; set; }
    public bool? IsActive { get; set; }
    public int? MaxRetries { get; set; }
    public int? RetryDelaySeconds { get; set; }
    public Dictionary<string, string>? CustomHeaders { get; set; }
}
