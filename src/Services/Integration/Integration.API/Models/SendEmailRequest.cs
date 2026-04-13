using System.ComponentModel.DataAnnotations;

namespace Integration.API.Models;

public class SendEmailRequest
{
    [Required]
    [EmailAddress]
    public string To { get; set; } = string.Empty;

    /// <summary>Required when TemplateId is not provided.</summary>
    public string? Subject { get; set; }

    /// <summary>Required when TemplateId is not provided.</summary>
    public string? Body { get; set; }

    /// <summary>Use a stored template instead of Subject/Body.</summary>
    public Guid? TemplateId { get; set; }

    /// <summary>Variables to substitute in the template (e.g. {"name": "John"} → {{name}}).</summary>
    public Dictionary<string, string>? Variables { get; set; }

    public bool IsHtml { get; set; } = true;
}
