using Document.Domain.Enums;

namespace Document.Domain.Entities;

/// <summary>
/// Represents a file/document in the system
/// </summary>
public class DocumentFile : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    
    // Storage
    public string StoragePath { get; set; } = string.Empty;
    public string BucketName { get; set; } = string.Empty;
    public string StorageProvider { get; set; } = "MinIO"; // MinIO, AzureBlob, Local
    
    // Categorization
    public DocumentCategory Category { get; set; }
    public string? Description { get; set; }
    public string? Tags { get; set; } // Comma-separated
    
    // Relationships
    public DocumentEntityType? EntityType { get; set; }
    public Guid? EntityId { get; set; }
    public string? EntityName { get; set; }
    
    // Versioning
    public int Version { get; set; } = 1;
    public Guid? PreviousVersionId { get; set; }
    public DocumentFile? PreviousVersion { get; set; }
    
    // Access control
    public bool IsPublic { get; set; }
    public DateTime? ExpiresAt { get; set; }
    
    // Metadata
    public string? FileHash { get; set; } // SHA256 for deduplication
    public string? ThumbnailPath { get; set; } // For images/PDFs
    public int? PageCount { get; set; } // For PDFs
    public int? Width { get; set; } // For images
    public int? Height { get; set; } // For images
    
    // Download tracking
    public int DownloadCount { get; set; }
    public DateTime? LastDownloadedAt { get; set; }
    
    // Navigation
    public ICollection<DocumentFile> Versions { get; set; } = new List<DocumentFile>();
}
