using Inventory.API.DTOs;
using Inventory.Domain.Entities;
using Inventory.Domain.Events;
using Inventory.Domain.Enums;
using Inventory.Infrastructure.Data;
using Inventory.Infrastructure.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SparePartController : ControllerBase
{
    private readonly InventoryDbContext _context;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<SparePartController> _logger;

    public SparePartController(
        InventoryDbContext context,
        IMessagePublisher messagePublisher,
        ILogger<SparePartController> logger)
    {
        _context = context;
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    private Guid GetTenantId() => Guid.Parse(User.FindFirst("TenantId")?.Value!);
    private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";

    [HttpGet]
    public async Task<ActionResult> GetSpareParts(
        [FromQuery] string? category = null,
        [FromQuery] Guid? supplierId = null,
        [FromQuery] bool? lowStock = null,
        [FromQuery] string? search = null)
    {
        var tenantId = GetTenantId();
        var query = _context.SpareParts
            .Include(sp => sp.Supplier)
            .Where(sp => sp.TenantId == tenantId && !sp.IsDeleted);

        if (!string.IsNullOrEmpty(category))
            query = query.Where(sp => sp.Category == category);

        if (supplierId.HasValue)
            query = query.Where(sp => sp.SupplierId == supplierId.Value);

        if (lowStock == true)
            query = query.Where(sp => sp.QuantityInStock < sp.MinimumStockLevel);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(sp =>
                sp.PartNumber.Contains(search) ||
                sp.Name.Contains(search) ||
                sp.Description!.Contains(search));

        var parts = await query.OrderBy(sp => sp.Name).ToListAsync();

        return Ok(new { totalCount = parts.Count, spareParts = parts });
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult> GetLowStockParts()
    {
        var tenantId = GetTenantId();
        var parts = await _context.SpareParts
            .Include(sp => sp.Supplier)
            .Where(sp => sp.TenantId == tenantId &&
                        !sp.IsDeleted &&
                        sp.QuantityInStock < sp.MinimumStockLevel)
            .OrderBy(sp => sp.QuantityInStock)
            .ToListAsync();

        return Ok(new { totalCount = parts.Count, spareParts = parts });
    }

    [HttpGet("stats")]
    public async Task<ActionResult<StockStatsResponse>> GetStats()
    {
        var tenantId = GetTenantId();
        var today = DateTime.UtcNow.Date;

        var stats = new StockStatsResponse
        {
            TotalParts = await _context.SpareParts
                .CountAsync(sp => sp.TenantId == tenantId && !sp.IsDeleted),

            LowStockParts = await _context.SpareParts
                .CountAsync(sp => sp.TenantId == tenantId &&
                                 !sp.IsDeleted &&
                                 sp.QuantityInStock < sp.MinimumStockLevel),

            OutOfStockParts = await _context.SpareParts
                .CountAsync(sp => sp.TenantId == tenantId &&
                                 !sp.IsDeleted &&
                                 sp.QuantityInStock == 0),

            TotalInventoryValue = await _context.SpareParts
                .Where(sp => sp.TenantId == tenantId && !sp.IsDeleted)
                .SumAsync(sp => sp.QuantityInStock * sp.UnitPrice),

            TotalMovementsToday = await _context.InventoryMovements
                .CountAsync(im => im.TenantId == tenantId &&
                                 im.CreatedAt.Date == today)
        };

        return Ok(stats);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SparePart>> GetSparePart(Guid id)
    {
        var tenantId = GetTenantId();
        var part = await _context.SpareParts
            .Include(sp => sp.Supplier)
            .FirstOrDefaultAsync(sp => sp.Id == id &&
                                      sp.TenantId == tenantId &&
                                      !sp.IsDeleted);

        if (part == null)
            return NotFound(new { message = "Spare part not found" });

        return Ok(part);
    }

    [HttpPost]
    public async Task<ActionResult<SparePart>> CreateSparePart(CreateSparePartRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var exists = await _context.SpareParts
            .AnyAsync(sp => sp.PartNumber == request.PartNumber &&
                           sp.TenantId == tenantId &&
                           !sp.IsDeleted);

        if (exists)
            return BadRequest(new { message = "Part number already exists" });

        var part = new SparePart
        {
            Id = Guid.NewGuid(),
            PartNumber = request.PartNumber,
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            Manufacturer = request.Manufacturer,
            UnitPrice = request.UnitPrice,
            QuantityInStock = request.QuantityInStock,
            MinimumStockLevel = request.MinimumStockLevel,
            ReorderLevel = request.ReorderLevel,
            Location = request.Location,
            SupplierId = request.SupplierId,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _context.SpareParts.Add(part);
        await _context.SaveChangesAsync();

        _messagePublisher.PublishSparePartCreated(new SparePartCreatedEvent
        {
            SparePartId = part.Id,
            PartNumber = part.PartNumber,
            Name = part.Name,
            QuantityInStock = part.QuantityInStock,
            TenantId = part.TenantId,
            CreatedAt = part.CreatedAt
        });

        _logger.LogInformation("Created spare part {PartNumber} for tenant {TenantId}",
            part.PartNumber, tenantId);

        return CreatedAtAction(nameof(GetSparePart), new { id = part.Id }, part);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSparePart(Guid id, UpdateSparePartRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var part = await _context.SpareParts
            .FirstOrDefaultAsync(sp => sp.Id == id &&
                                      sp.TenantId == tenantId &&
                                      !sp.IsDeleted);

        if (part == null)
            return NotFound(new { message = "Spare part not found" });

        part.Name = request.Name;
        part.Description = request.Description;
        part.Category = request.Category;
        part.Manufacturer = request.Manufacturer;
        part.UnitPrice = request.UnitPrice;
        part.MinimumStockLevel = request.MinimumStockLevel;
        part.ReorderLevel = request.ReorderLevel;
        part.Location = request.Location;
        part.SupplierId = request.SupplierId;
        part.UpdatedAt = DateTime.UtcNow;
        part.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated spare part {PartNumber}", part.PartNumber);

        return Ok(part);
    }

    [HttpPost("{id}/adjust-stock")]
    public async Task<IActionResult> AdjustStock(Guid id, AdjustStockRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var part = await _context.SpareParts
            .FirstOrDefaultAsync(sp => sp.Id == id &&
                                      sp.TenantId == tenantId &&
                                      !sp.IsDeleted);

        if (part == null)
            return NotFound(new { message = "Spare part not found" });

        var oldQuantity = part.QuantityInStock;
        var newQuantity = oldQuantity + request.AdjustmentQuantity;

        if (newQuantity < 0)
            return BadRequest(new { message = "Insufficient stock for this adjustment" });

        part.QuantityInStock = newQuantity;
        part.UpdatedAt = DateTime.UtcNow;
        part.UpdatedBy = userId;

        var movement = new InventoryMovement
        {
            Id = Guid.NewGuid(),
            SparePartId = part.Id,
            MovementType = request.MovementType,
            Quantity = Math.Abs(request.AdjustmentQuantity),
            UnitPrice = part.UnitPrice,
            ReferenceType = request.ReferenceType,
            ReferenceId = request.ReferenceId,
            Notes = request.Notes,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _context.InventoryMovements.Add(movement);
        await _context.SaveChangesAsync();

        _messagePublisher.PublishStockAdjusted(new StockAdjustedEvent
        {
            SparePartId = part.Id,
            PartNumber = part.PartNumber,
            OldQuantity = oldQuantity,
            NewQuantity = newQuantity,
            AdjustmentAmount = request.AdjustmentQuantity,
            TenantId = tenantId,
            AdjustedAt = DateTime.UtcNow
        });

        if (newQuantity < part.MinimumStockLevel && oldQuantity >= part.MinimumStockLevel)
        {
            _messagePublisher.PublishLowStock(new LowStockEvent
            {
                SparePartId = part.Id,
                PartNumber = part.PartNumber,
                Name = part.Name,
                CurrentStock = newQuantity,
                MinimumStockLevel = part.MinimumStockLevel,
                TenantId = tenantId,
                DetectedAt = DateTime.UtcNow
            });

            _logger.LogWarning("Low stock alert for part {PartNumber}: {CurrentStock} < {MinLevel}",
                part.PartNumber, newQuantity, part.MinimumStockLevel);
        }

        _logger.LogInformation("Adjusted stock for part {PartNumber}: {OldQty} → {NewQty}",
            part.PartNumber, oldQuantity, newQuantity);

        return Ok(new
        {
            message = "Stock adjusted successfully",
            sparePart = part,
            movement = movement
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSparePart(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var part = await _context.SpareParts
            .FirstOrDefaultAsync(sp => sp.Id == id &&
                                      sp.TenantId == tenantId &&
                                      !sp.IsDeleted);

        if (part == null)
            return NotFound(new { message = "Spare part not found" });

        part.IsDeleted = true;
        part.UpdatedAt = DateTime.UtcNow;
        part.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted spare part {PartNumber}", part.PartNumber);

        return NoContent();
    }
}
