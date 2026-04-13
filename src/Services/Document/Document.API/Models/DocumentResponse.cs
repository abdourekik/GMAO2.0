using Document.Domain.Entities;
using Document.Domain.Enums;

namespace Document.API.Models;

public class DocumentResponse
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileSizeFormatted { get; set; } = string.Empty;
    public string StorageProvider { get; set; } = string.Empty;
    public DocumentCategory Category { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Tags { get; set; }
    public DocumentEntityType? EntityType { get; set; }
    public Guid? EntityId { get; set; }
    public string? EntityName { get; set; }
    public int Version { get; set; }
    public bool IsPublic { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int DownloadCount { get; set; }
    public DateTime? LastDownloadedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }

    public static DocumentResponse FromEntity(DocumentFile d) => new()
    {
        Id = d.Id,
        FileName = d.FileName,
        OriginalFileName = d.OriginalFileName,
        ContentType = d.ContentType,
        FileSizeBytes = d.FileSizeBytes,
        FileSizeFormatted = FormatFileSize(d.FileSizeBytes),
        StorageProvider = d.StorageProvider,
        Category = d.Category,
        CategoryName = d.Category.ToString(),
        Description = d.Description,
        Tags = d.Tags,
        EntityType = d.EntityType,
        EntityId = d.EntityId,
        EntityName = d.EntityName,
        Version = d.Version,
        IsPublic = d.IsPublic,
        ExpiresAt = d.ExpiresAt,
        DownloadCount = d.DownloadCount,
        LastDownloadedAt = d.LastDownloadedAt,
        CreatedAt = d.CreatedAt,
        UpdatedAt = d.UpdatedAt,
        CreatedBy = d.CreatedBy
    };

    private static string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
        return $"{bytes / (1024.0 * 1024 * 1024):F1} GB";
    }
}
