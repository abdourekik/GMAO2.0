using Inventory.API.DTOs;
using Inventory.Domain.Entities;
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
public class SupplierController : ControllerBase
{
    private readonly InventoryDbContext _context;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<SupplierController> _logger;

    public SupplierController(
        InventoryDbContext context,
        IMessagePublisher messagePublisher,
        ILogger<SupplierController> logger)
    {
        _context = context;
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    private Guid GetTenantId() => Guid.Parse(User.FindFirst("TenantId")?.Value!);
    private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";

    [HttpGet]
    public async Task<ActionResult> GetSuppliers([FromQuery] string? search = null)
    {
        var tenantId = GetTenantId();
        var query = _context.Suppliers
            .Where(s => s.TenantId == tenantId && !s.IsDeleted);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(s => s.CompanyName.Contains(search));

        var suppliers = await query.OrderBy(s => s.CompanyName).ToListAsync();

        return Ok(new { totalCount = suppliers.Count, suppliers });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Supplier>> GetSupplier(Guid id)
    {
        var tenantId = GetTenantId();
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == id &&
                                     s.TenantId == tenantId &&
                                     !s.IsDeleted);

        if (supplier == null)
            return NotFound(new { message = "Supplier not found" });

        return Ok(supplier);
    }

    [HttpPost]
    public async Task<ActionResult<Supplier>> CreateSupplier(CreateSupplierRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var supplier = new Supplier
        {
            Id = Guid.NewGuid(),
            CompanyName = request.CompanyName,
            ContactPerson = request.ContactPerson,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            Rating = request.Rating,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        _messagePublisher.PublishSupplierCreated(new
        {
            SupplierId = supplier.Id,
            CompanyName = supplier.CompanyName,
            TenantId = supplier.TenantId,
            CreatedAt = supplier.CreatedAt
        });

        _logger.LogInformation("Created supplier {CompanyName}", supplier.CompanyName);

        return CreatedAtAction(nameof(GetSupplier), new { id = supplier.Id }, supplier);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSupplier(Guid id, UpdateSupplierRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == id &&
                                     s.TenantId == tenantId &&
                                     !s.IsDeleted);

        if (supplier == null)
            return NotFound(new { message = "Supplier not found" });

        supplier.CompanyName = request.CompanyName;
        supplier.ContactPerson = request.ContactPerson;
        supplier.Email = request.Email;
        supplier.Phone = request.Phone;
        supplier.Address = request.Address;
        supplier.Rating = request.Rating;
        supplier.UpdatedAt = DateTime.UtcNow;
        supplier.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated supplier {CompanyName}", supplier.CompanyName);

        return Ok(supplier);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSupplier(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == id &&
                                     s.TenantId == tenantId &&
                                     !s.IsDeleted);

        if (supplier == null)
            return NotFound(new { message = "Supplier not found" });

        supplier.IsDeleted = true;
        supplier.UpdatedAt = DateTime.UtcNow;
        supplier.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted supplier {CompanyName}", supplier.CompanyName);

        return NoContent();
    }
}
