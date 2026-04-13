using System.ComponentModel.DataAnnotations;

namespace Integration.API.Models;

public class CreateEmailTemplateRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    public string? PlainTextBody { get; set; }

    /// <summary>JSON array of variable names used in the template, e.g. ["name","workOrderNumber"]</summary>
    public string? Variables { get; set; }

    public bool IsHtml { get; set; } = true;

    /// <summary>e.g. "WorkOrder", "Notification", "System"</summary>
    public string? Category { get; set; }
}
