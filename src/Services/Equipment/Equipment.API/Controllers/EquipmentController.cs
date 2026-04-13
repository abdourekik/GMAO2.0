using Equipment.API.DTOs;
using Equipment.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Equipment.Infrastructure.Messaging;
using Equipment.Domain.Events;

namespace Equipment.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EquipmentController : ControllerBase
{
    private readonly EquipmentDbContext _context;
    private readonly IMessagePublisher _messagePublisher;

    public EquipmentController(EquipmentDbContext context, IMessagePublisher messagePublisher)
    {
        _context = context;
        _messagePublisher = messagePublisher;
    }

    private Guid GetTenantId()
    {
        var tenantIdClaim = User.FindFirst("TenantId")?.Value;
        return Guid.Parse(tenantIdClaim!);
    }

    private string GetUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
    }

    // GET: api/Equipment
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Domain.Entities.Equipment>>> GetEquipments(
        [FromQuery] string? status = null,
        [FromQuery] string? category = null,
        [FromQuery] string? search = null)
    {
        var tenantId = GetTenantId();
        
        var query = _context.Equipments
            .Where(e => e.TenantId == tenantId && !e.IsDeleted);

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(e => e.Status == status);
        }

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(e => e.Category == category);
        }

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(e => 
                e.Name.Contains(search) || 
                e.Description!.Contains(search) ||
                e.SerialNumber!.Contains(search));
        }

        var equipments = await query
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();

        return Ok(new
        {
            totalCount = equipments.Count,
            equipments = equipments
        });
    }

    // GET: api/Equipment/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Domain.Entities.Equipment>> GetEquipment(Guid id)
    {
        var tenantId = GetTenantId();
        
        var equipment = await _context.Equipments
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId && !e.IsDeleted);

        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found" });
        }

        return Ok(equipment);
    }

    // POST: api/Equipment
    [HttpPost]
    public async Task<ActionResult<Domain.Entities.Equipment>> CreateEquipment(CreateEquipmentRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var equipment = new Domain.Entities.Equipment
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            SerialNumber = request.SerialNumber,
            Model = request.Model,
            Manufacturer = request.Manufacturer,
            PurchaseDate = request.PurchaseDate,
            PurchasePrice = request.PurchasePrice,
            Status = request.Status,
            Location = request.Location,
            Category = request.Category,
            Notes = request.Notes,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            IsDeleted = false
        };

        _context.Equipments.Add(equipment);
        await _context.SaveChangesAsync();

        // Publish event to RabbitMQ
        var equipmentEvent = new EquipmentCreatedEvent
        {
            EquipmentId = equipment.Id,
            Name = equipment.Name,
            SerialNumber = equipment.SerialNumber,
            TenantId = equipment.TenantId,
            CreatedAt = equipment.CreatedAt,
            CreatedBy = equipment.CreatedBy ?? "system"
        };
        _messagePublisher.PublishEquipmentCreated(equipmentEvent);

        return CreatedAtAction(nameof(GetEquipment), new { id = equipment.Id }, equipment);
    }

    // PUT: api/Equipment/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEquipment(Guid id, UpdateEquipmentRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var equipment = await _context.Equipments
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId && !e.IsDeleted);

        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found" });
        }

        equipment.Name = request.Name;
        equipment.Description = request.Description;
        equipment.SerialNumber = request.SerialNumber;
        equipment.Model = request.Model;
        equipment.Manufacturer = request.Manufacturer;
        equipment.PurchaseDate = request.PurchaseDate;
        equipment.PurchasePrice = request.PurchasePrice;
        equipment.Status = request.Status;
        equipment.Location = request.Location;
        equipment.Category = request.Category;
        equipment.LastMaintenanceDate = request.LastMaintenanceDate;
        equipment.NextMaintenanceDate = request.NextMaintenanceDate;
        equipment.Notes = request.Notes;
        equipment.UpdatedAt = DateTime.UtcNow;
        equipment.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return Ok(equipment);
    }

    // DELETE: api/Equipment/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEquipment(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var equipment = await _context.Equipments
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId && !e.IsDeleted);

        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found" });
        }

        // Soft delete
        equipment.IsDeleted = true;
        equipment.UpdatedAt = DateTime.UtcNow;
        equipment.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Equipment deleted successfully" });
    }

    // GET: api/Equipment/health
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", service = "Equipment API", timestamp = DateTime.UtcNow });
    }

    // GET: api/Equipment/stats
    [HttpGet("stats")]
    public async Task<ActionResult> GetStats()
    {
        var tenantId = GetTenantId();

        var total = await _context.Equipments
            .CountAsync(e => e.TenantId == tenantId && !e.IsDeleted);

        var active = await _context.Equipments
            .CountAsync(e => e.TenantId == tenantId && !e.IsDeleted && e.Status == "Active");

        var maintenance = await _context.Equipments
            .CountAsync(e => e.TenantId == tenantId && !e.IsDeleted && e.Status == "Maintenance");

        var retired = await _context.Equipments
            .CountAsync(e => e.TenantId == tenantId && !e.IsDeleted && e.Status == "Retired");

        return Ok(new
        {
            total,
            active,
            maintenance,
            retired,
            inactive = total - active - maintenance - retired
        });
    }
}