using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryMovementController : ControllerBase
{
    private readonly InventoryDbContext _context;

    public InventoryMovementController(InventoryDbContext context)
    {
        _context = context;
    }

    private Guid GetTenantId() => Guid.Parse(User.FindFirst("TenantId")?.Value!);

    [HttpGet]
    public async Task<ActionResult> GetMovements(
        [FromQuery] Guid? sparePartId = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var tenantId = GetTenantId();
        var query = _context.InventoryMovements
            .Include(im => im.SparePart)
            .Where(im => im.TenantId == tenantId);

        if (sparePartId.HasValue)
            query = query.Where(im => im.SparePartId == sparePartId.Value);

        if (fromDate.HasValue)
            query = query.Where(im => im.CreatedAt >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(im => im.CreatedAt <= toDate.Value);

        var movements = await query
            .OrderByDescending(im => im.CreatedAt)
            .Take(100)
            .ToListAsync();

        return Ok(new { totalCount = movements.Count, movements });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<InventoryMovement>> GetMovement(Guid id)
    {
        var tenantId = GetTenantId();
        var movement = await _context.InventoryMovements
            .Include(im => im.SparePart)
            .FirstOrDefaultAsync(im => im.Id == id && im.TenantId == tenantId);

        if (movement == null)
            return NotFound(new { message = "Movement not found" });

        return Ok(movement);
    }
}
