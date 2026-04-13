using Document.Domain.Enums;

namespace Document.API.Models;

public class UploadDocumentRequest
{
    public IFormFile File { get; set; } = null!;
    public DocumentCategory Category { get; set; } = DocumentCategory.Other;
    public string? Description { get; set; }
    public string? Tags { get; set; }
    public DocumentEntityType? EntityType { get; set; }
    public Guid? EntityId { get; set; }
    public string? EntityName { get; set; }
    public bool IsPublic { get; set; }
}
