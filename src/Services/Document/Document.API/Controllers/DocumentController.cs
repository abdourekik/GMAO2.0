using Document.API.Models;
using Document.Domain.Entities;
using Document.Domain.Enums;
using Document.Domain.Events;
using Document.Infrastructure.Data;
using Document.Infrastructure.Messaging;
using Document.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;

namespace Document.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentController : ControllerBase
{
    private readonly DocumentDbContext _context;
    private readonly IFileStorageService _fileStorage;
    private readonly IMessagePublisher _messagePublisher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DocumentController> _logger;

    private const string DefaultBucket = "gmao-documents";

    public DocumentController(
        DocumentDbContext context,
        IFileStorageService fileStorage,
        IMessagePublisher messagePublisher,
        IConfiguration configuration,
        ILogger<DocumentController> logger)
    {
        _context = context;
        _fileStorage = fileStorage;
        _messagePublisher = messagePublisher;
        _configuration = configuration;
        _logger = logger;
    }

    // POST /api/document/upload
    [HttpPost("upload")]
    [RequestFormLimits(MultipartBodyLengthLimit = 52_428_800)]
    public async Task<IActionResult> Upload([FromForm] UploadDocumentRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        if (tenantId == Guid.Empty) return Unauthorized();

        if (request.File == null || request.File.Length == 0)
            return BadRequest(new { message = "No file provided" });

        // Validate file size
        var maxFileSize = _configuration.GetValue<long>("FileUpload:MaxFileSizeBytes", 52_428_800);
        if (request.File.Length > maxFileSize)
            return BadRequest(new { message = $"File exceeds maximum allowed size of {maxFileSize / 1024 / 1024} MB" });

        // Validate file extension
        var extension = Path.GetExtension(request.File.FileName).ToLowerInvariant();
        var allowedExtensions = _configuration.GetSection("FileUpload:AllowedExtensions").Get<string[]>()
            ?? Array.Empty<string>();

        if (allowedExtensions.Length > 0 && !allowedExtensions.Contains(extension))
            return BadRequest(new { message = $"File type '{extension}' is not allowed" });

        // Read file into memory, compute hash, then upload
        using var memoryStream = new MemoryStream();
        await request.File.CopyToAsync(memoryStream);

        // Compute SHA256 for deduplication
        memoryStream.Position = 0;
        string fileHash;
        using (var sha256 = SHA256.Create())
        {
            var hashBytes = await sha256.ComputeHashAsync(memoryStream);
            fileHash = Convert.ToHexString(hashBytes).ToLower();
        }

        // Generate unique storage name: {tenantId}/{category}/{guid}{ext}
        var uniqueId = Guid.NewGuid();
        var storageName = $"{tenantId}/{request.Category}/{uniqueId}{extension}";

        // Upload to MinIO
        memoryStream.Position = 0;
        await _fileStorage.UploadFileAsync(memoryStream, storageName, request.File.ContentType, DefaultBucket);

        // Save metadata
        var document = new DocumentFile
        {
            Id = uniqueId,
            TenantId = tenantId,
            FileName = storageName,
            OriginalFileName = request.File.FileName,
            ContentType = request.File.ContentType,
            FileSizeBytes = request.File.Length,
            StoragePath = storageName,
            BucketName = DefaultBucket,
            StorageProvider = "MinIO",
            Category = request.Category,
            Description = request.Description,
            Tags = request.Tags,
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            EntityName = request.EntityName,
            IsPublic = request.IsPublic,
            FileHash = fileHash,
            Version = 1,
            DownloadCount = 0,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("document.uploaded", new DocumentUploadedEvent
        {
            DocumentId = document.Id,
            FileName = document.OriginalFileName,
            ContentType = document.ContentType,
            FileSizeBytes = document.FileSizeBytes,
            Category = document.Category.ToString(),
            EntityType = document.EntityType?.ToString(),
            EntityId = document.EntityId,
            TenantId = tenantId,
            UploadedBy = userId,
            UploadedAt = document.CreatedAt
        });

        _logger.LogInformation(
            "Document {DocumentId} ({FileName}) uploaded by {UserId}",
            document.Id, document.OriginalFileName, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = document.Id },
            DocumentResponse.FromEntity(document));
    }

    // GET /api/document
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] DocumentCategory? category,
        [FromQuery] DocumentEntityType? entityType,
        [FromQuery] Guid? entityId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var tenantId = GetTenantId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var query = _context.Documents.Where(d => d.TenantId == tenantId);

        if (category.HasValue)
            query = query.Where(d => d.Category == category.Value);

        if (entityType.HasValue)
            query = query.Where(d => d.EntityType == entityType.Value);

        if (entityId.HasValue)
            query = query.Where(d => d.EntityId == entityId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d =>
                d.OriginalFileName.Contains(search) ||
                (d.Description != null && d.Description.Contains(search)) ||
                (d.Tags != null && d.Tags.Contains(search)) ||
                (d.EntityName != null && d.EntityName.Contains(search)));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => DocumentResponse.FromEntity(d))
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    // GET /api/document/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var tenantId = GetTenantId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var today = DateTime.UtcNow.Date;

        var docs = await _context.Documents
            .Where(d => d.TenantId == tenantId)
            .ToListAsync();

        var countByCategory = docs
            .GroupBy(d => d.Category.ToString())
            .ToDictionary(g => g.Key, g => g.Count());

        var sizeByCategory = docs
            .GroupBy(d => d.Category.ToString())
            .ToDictionary(g => g.Key, g => g.Sum(d => d.FileSizeBytes));

        var totalSizeBytes = docs.Sum(d => d.FileSizeBytes);

        var stats = new DocumentStatsResponse
        {
            TotalDocuments = docs.Count,
            TotalSizeBytes = totalSizeBytes,
            TotalSizeFormatted = FormatFileSize(totalSizeBytes),
            UploadedToday = docs.Count(d => d.CreatedAt >= today),
            TotalDownloads = docs.Sum(d => d.DownloadCount),
            CountByCategory = countByCategory,
            SizeByCategory = sizeByCategory
        };

        return Ok(stats);
    }

    // GET /api/document/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var tenantId = GetTenantId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId);

        if (document == null)
            return NotFound(new { message = $"Document {id} not found" });

        return Ok(DocumentResponse.FromEntity(document));
    }

    // GET /api/document/{id}/download
    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId);

        if (document == null)
            return NotFound(new { message = $"Document {id} not found" });

        var stream = await _fileStorage.DownloadFileAsync(document.StoragePath, document.BucketName);

        // Update download tracking
        document.DownloadCount++;
        document.LastDownloadedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("document.downloaded", new DocumentDownloadedEvent
        {
            DocumentId = document.Id,
            FileName = document.OriginalFileName,
            TenantId = tenantId,
            DownloadedBy = userId,
            DownloadedAt = DateTime.UtcNow
        });

        _logger.LogInformation("Document {DocumentId} downloaded by {UserId}", id, userId);

        return File(stream, document.ContentType, document.OriginalFileName);
    }

    // GET /api/document/{id}/url
    [HttpGet("{id:guid}/url")]
    public async Task<IActionResult> GetPresignedUrl(Guid id, [FromQuery] int expiryMinutes = 60)
    {
        var tenantId = GetTenantId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId);

        if (document == null)
            return NotFound(new { message = $"Document {id} not found" });

        var url = await _fileStorage.GetPresignedDownloadUrlAsync(
            document.StoragePath,
            document.BucketName,
            Math.Clamp(expiryMinutes, 1, 1440));

        return Ok(new
        {
            documentId = id,
            fileName = document.OriginalFileName,
            url,
            expiresInMinutes = expiryMinutes,
            expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes)
        });
    }

    // DELETE /api/document/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId);

        if (document == null)
            return NotFound(new { message = $"Document {id} not found" });

        document.IsDeleted = true;
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("document.deleted", new DocumentDeletedEvent
        {
            DocumentId = document.Id,
            FileName = document.OriginalFileName,
            TenantId = tenantId,
            DeletedBy = userId,
            DeletedAt = DateTime.UtcNow
        });

        _logger.LogInformation("Document {DocumentId} deleted (soft) by {UserId}", id, userId);

        return NoContent();
    }

    // GET /api/document/health
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", service = "DocumentService", timestamp = DateTime.UtcNow });
    }

    private Guid GetTenantId()
    {
        var claim = User.FindFirst("TenantId")?.Value;
        return Guid.TryParse(claim, out var id) ? id : Guid.Empty;
    }

    private string GetUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";
    }

    private static string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
        return $"{bytes / (1024.0 * 1024 * 1024):F1} GB";
    }
}
