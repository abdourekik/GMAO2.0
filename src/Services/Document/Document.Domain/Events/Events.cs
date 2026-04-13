namespace Document.Domain.Events;

public class DocumentUploadedEvent
{
    public Guid DocumentId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? EntityType { get; set; }
    public Guid? EntityId { get; set; }
    public Guid TenantId { get; set; }
    public string UploadedBy { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
}

public class DocumentDownloadedEvent
{
    public Guid DocumentId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public string DownloadedBy { get; set; } = string.Empty;
    public DateTime DownloadedAt { get; set; }
}

public class DocumentDeletedEvent
{
    public Guid DocumentId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public string DeletedBy { get; set; } = string.Empty;
    public DateTime DeletedAt { get; set; }
}
