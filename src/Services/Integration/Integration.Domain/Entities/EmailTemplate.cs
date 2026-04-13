namespace Integration.Domain.Entities;

/// <summary>
/// Email template for sending notifications
/// </summary>
public class EmailTemplate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty; // HTML or plain text
    public string? PlainTextBody { get; set; }
    
    // Template variables (e.g., {{name}}, {{workOrderNumber}})
    public string? Variables { get; set; } // JSON array of variable names
    
    // Settings
    public bool IsHtml { get; set; } = true;
    public bool IsActive { get; set; } = true;
    
    // Category
    public string? Category { get; set; } // e.g., "WorkOrder", "Notification"
}
