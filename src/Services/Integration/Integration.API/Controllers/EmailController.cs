using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Integration.API.Models;
using Integration.API.Services;
using Integration.Domain.Entities;
using Integration.Infrastructure.Data;

namespace Integration.API.Controllers;

[ApiController]
[Route("api/email")]
[Authorize(Roles = "Admin")]
public class EmailController : ControllerBase
{
    private readonly IntegrationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<EmailController> _logger;

    public EmailController(
        IntegrationDbContext context,
        IEmailService emailService,
        ILogger<EmailController> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    // GET /api/email/templates
    [HttpGet("templates")]
    public async Task<IActionResult> GetTemplates(
        [FromQuery] string? category,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = _context.EmailTemplates.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(t => t.Category == category);

        if (isActive.HasValue)
            query = query.Where(t => t.IsActive == isActive.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(t => t.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new
            {
                t.Id,
                t.TenantId,
                t.Name,
                t.Subject,
                t.Category,
                t.IsHtml,
                t.IsActive,
                t.Variables,
                t.CreatedAt,
                t.UpdatedAt
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    // GET /api/email/templates/{id}
    [HttpGet("templates/{id:guid}")]
    public async Task<IActionResult> GetTemplate(Guid id)
    {
        var template = await _context.EmailTemplates.FindAsync(id);
        if (template == null)
            return NotFound(new { message = $"Email template {id} not found" });

        return Ok(template);
    }

    // POST /api/email/templates
    [HttpPost("templates")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateEmailTemplateRequest request)
    {
        var template = new EmailTemplate
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Subject = request.Subject,
            Body = request.Body,
            PlainTextBody = request.PlainTextBody,
            Variables = request.Variables,
            IsHtml = request.IsHtml,
            IsActive = true,
            Category = request.Category,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = GetUserId()
        };

        _context.EmailTemplates.Add(template);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Email template {Id} ({Name}) created", template.Id, template.Name);
        return CreatedAtAction(nameof(GetTemplate), new { id = template.Id }, template);
    }

    // DELETE /api/email/templates/{id}
    [HttpDelete("templates/{id:guid}")]
    public async Task<IActionResult> DeleteTemplate(Guid id)
    {
        var template = await _context.EmailTemplates.FindAsync(id);
        if (template == null)
            return NotFound(new { message = $"Email template {id} not found" });

        template.IsDeleted = true;
        template.IsActive = false;
        template.UpdatedAt = DateTime.UtcNow;
        template.UpdatedBy = GetUserId();

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // POST /api/email/send
    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] SendEmailRequest request)
    {
        bool sent;

        if (request.TemplateId.HasValue)
        {
            sent = await _emailService.SendFromTemplateAsync(
                request.TemplateId.Value, request.To, request.Variables);
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.Subject) || string.IsNullOrWhiteSpace(request.Body))
                return BadRequest(new { message = "Subject and Body are required when not using a template" });

            sent = await _emailService.SendAsync(request.To, request.Subject, request.Body, request.IsHtml);
        }

        if (sent)
        {
            _logger.LogInformation("Email sent to {To}", request.To);
            return Ok(new { message = "Email sent successfully", to = request.To });
        }

        return StatusCode(502, new { message = "Email delivery failed" });
    }

    private string GetUserId() =>
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "unknown";
}
