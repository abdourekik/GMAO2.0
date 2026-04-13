using WorkOrder.API.DTOs;
using WorkOrder.Infrastructure.Data;
using WorkOrder.Infrastructure.Messaging;
using WorkOrder.Domain.Enums;
using WorkOrder.Domain.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace WorkOrder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkOrderController : ControllerBase
{
    private readonly WorkOrderDbContext _context;
    private readonly IMessagePublisher _messagePublisher;

    public WorkOrderController(WorkOrderDbContext context, IMessagePublisher messagePublisher)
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

    // GET: api/WorkOrder
    [HttpGet]
    public async Task<ActionResult> GetWorkOrders(
        [FromQuery] string? status = null,
        [FromQuery] string? priority = null,
        [FromQuery] Guid? equipmentId = null,
        [FromQuery] Guid? assignedToUserId = null)
    {
        var tenantId = GetTenantId();
        
        var query = _context.WorkOrders
            .Where(w => w.TenantId == tenantId && !w.IsDeleted);

        if (!string.IsNullOrEmpty(status))
        {
            if (Enum.TryParse<WorkOrderStatus>(status, true, out var statusEnum))
            {
                query = query.Where(w => w.Status == statusEnum);
            }
        }

        if (!string.IsNullOrEmpty(priority))
        {
            if (Enum.TryParse<WorkOrderPriority>(priority, true, out var priorityEnum))
            {
                query = query.Where(w => w.Priority == priorityEnum);
            }
        }

        if (equipmentId.HasValue)
        {
            query = query.Where(w => w.EquipmentId == equipmentId.Value);
        }

        if (assignedToUserId.HasValue)
        {
            query = query.Where(w => w.AssignedToUserId == assignedToUserId.Value);
        }

        var workOrders = await query
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();

        return Ok(new
        {
            totalCount = workOrders.Count,
            workOrders = workOrders
        });
    }

    // GET: api/WorkOrder/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult> GetWorkOrder(Guid id)
    {
        var tenantId = GetTenantId();
        
        var workOrder = await _context.WorkOrders
            .FirstOrDefaultAsync(w => w.Id == id && w.TenantId == tenantId && !w.IsDeleted);

        if (workOrder == null)
        {
            return NotFound(new { message = "Work order not found" });
        }

        return Ok(workOrder);
    }

    // POST: api/WorkOrder
    [HttpPost]
    public async Task<ActionResult> CreateWorkOrder(CreateWorkOrderRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        if (!Enum.TryParse<WorkOrderPriority>(request.Priority, true, out var priority))
        {
            priority = WorkOrderPriority.Medium;
        }

        if (!Enum.TryParse<WorkOrderType>(request.Type, true, out var type))
        {
            type = WorkOrderType.Corrective;
        }

        var workOrder = new Domain.Entities.WorkOrder
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            EquipmentId = request.EquipmentId,
            EquipmentName = request.EquipmentName,
            Priority = priority,
            Type = type,
            Status = WorkOrderStatus.Open,
            ScheduledStartDate = request.ScheduledStartDate,
            DueDate = request.DueDate,
            EstimatedHours = request.EstimatedHours,
            Notes = request.Notes,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            IsDeleted = false
        };

        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        var workOrderEvent = new WorkOrderCreatedEvent
        {
            WorkOrderId = workOrder.Id,
            Title = workOrder.Title,
            EquipmentId = workOrder.EquipmentId,
            EquipmentName = workOrder.EquipmentName,
            Priority = workOrder.Priority.ToString(),
            Type = workOrder.Type.ToString(),
            TenantId = workOrder.TenantId,
            CreatedAt = workOrder.CreatedAt,
            CreatedBy = workOrder.CreatedBy ?? "system"
        };
        _messagePublisher.PublishWorkOrderCreated(workOrderEvent);

        return CreatedAtAction(nameof(GetWorkOrder), new { id = workOrder.Id }, workOrder);
    }

    // PUT: api/WorkOrder/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateWorkOrder(Guid id, UpdateWorkOrderRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var workOrder = await _context.WorkOrders
            .FirstOrDefaultAsync(w => w.Id == id && w.TenantId == tenantId && !w.IsDeleted);

        if (workOrder == null)
        {
            return NotFound(new { message = "Work order not found" });
        }

        if (Enum.TryParse<WorkOrderPriority>(request.Priority, true, out var priority))
        {
            workOrder.Priority = priority;
        }

        if (Enum.TryParse<WorkOrderType>(request.Type, true, out var type))
        {
            workOrder.Type = type;
        }

        workOrder.Title = request.Title;
        workOrder.Description = request.Description;
        workOrder.ScheduledStartDate = request.ScheduledStartDate;
        workOrder.DueDate = request.DueDate;
        workOrder.EstimatedHours = request.EstimatedHours;
        workOrder.Notes = request.Notes;
        workOrder.UpdatedAt = DateTime.UtcNow;
        workOrder.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return Ok(workOrder);
    }

    // POST: api/WorkOrder/{id}/assign
    [HttpPost("{id}/assign")]
    public async Task<IActionResult> AssignWorkOrder(Guid id, AssignWorkOrderRequest request)
    {
        var tenantId = GetTenantId();

        var workOrder = await _context.WorkOrders
            .FirstOrDefaultAsync(w => w.Id == id && w.TenantId == tenantId && !w.IsDeleted);

        if (workOrder == null)
        {
            return NotFound(new { message = "Work order not found" });
        }

        workOrder.AssignedToUserId = request.AssignedToUserId;
        workOrder.AssignedToUserName = request.AssignedToUserName;
        workOrder.AssignedAt = DateTime.UtcNow;
        workOrder.Status = WorkOrderStatus.Assigned;
        workOrder.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var assignedEvent = new WorkOrderAssignedEvent
        {
            WorkOrderId = workOrder.Id,
            Title = workOrder.Title,
            AssignedToUserId = request.AssignedToUserId,
            AssignedToUserName = request.AssignedToUserName,
            TenantId = workOrder.TenantId,
            AssignedAt = workOrder.AssignedAt.Value
        };
        _messagePublisher.PublishWorkOrderAssigned(assignedEvent);

        return Ok(workOrder);
    }

    // POST: api/WorkOrder/{id}/start
    [HttpPost("{id}/start")]
    public async Task<IActionResult> StartWorkOrder(Guid id)
    {
        var tenantId = GetTenantId();

        var workOrder = await _context.WorkOrders
            .FirstOrDefaultAsync(w => w.Id == id && w.TenantId == tenantId && !w.IsDeleted);

        if (workOrder == null)
        {
            return NotFound(new { message = "Work order not found" });
        }

        workOrder.StartedAt = DateTime.UtcNow;
        workOrder.Status = WorkOrderStatus.InProgress;
        workOrder.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(workOrder);
    }

    // POST: api/WorkOrder/{id}/complete
    [HttpPost("{id}/complete")]
    public async Task<IActionResult> CompleteWorkOrder(Guid id, CompleteWorkOrderRequest request)
    {
        var tenantId = GetTenantId();

        var workOrder = await _context.WorkOrders
            .FirstOrDefaultAsync(w => w.Id == id && w.TenantId == tenantId && !w.IsDeleted);

        if (workOrder == null)
        {
            return NotFound(new { message = "Work order not found" });
        }

        workOrder.CompletedAt = DateTime.UtcNow;
        workOrder.ActualHours = request.ActualHours;
        workOrder.CompletionNotes = request.CompletionNotes;
        workOrder.Status = WorkOrderStatus.Completed;
        workOrder.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var completedEvent = new WorkOrderCompletedEvent
        {
            WorkOrderId = workOrder.Id,
            Title = workOrder.Title,
            EquipmentId = workOrder.EquipmentId,
            TenantId = workOrder.TenantId,
            CompletedAt = workOrder.CompletedAt.Value,
            ActualHours = workOrder.ActualHours,
            CompletionNotes = workOrder.CompletionNotes
        };
        _messagePublisher.PublishWorkOrderCompleted(completedEvent);

        return Ok(workOrder);
    }

    // DELETE: api/WorkOrder/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWorkOrder(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();

        var workOrder = await _context.WorkOrders
            .FirstOrDefaultAsync(w => w.Id == id && w.TenantId == tenantId && !w.IsDeleted);

        if (workOrder == null)
        {
            return NotFound(new { message = "Work order not found" });
        }

        workOrder.IsDeleted = true;
        workOrder.UpdatedAt = DateTime.UtcNow;
        workOrder.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Work order deleted successfully" });
    }

    // GET: api/WorkOrder/health
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", service = "WorkOrder API", timestamp = DateTime.UtcNow });
    }

    // GET: api/WorkOrder/stats
    [HttpGet("stats")]
    public async Task<ActionResult> GetStats()
    {
        var tenantId = GetTenantId();

        var total = await _context.WorkOrders
            .CountAsync(w => w.TenantId == tenantId && !w.IsDeleted);

        var open = await _context.WorkOrders
            .CountAsync(w => w.TenantId == tenantId && !w.IsDeleted && w.Status == WorkOrderStatus.Open);

        var assigned = await _context.WorkOrders
            .CountAsync(w => w.TenantId == tenantId && !w.IsDeleted && w.Status == WorkOrderStatus.Assigned);

        var inProgress = await _context.WorkOrders
            .CountAsync(w => w.TenantId == tenantId && !w.IsDeleted && w.Status == WorkOrderStatus.InProgress);

        var completed = await _context.WorkOrders
            .CountAsync(w => w.TenantId == tenantId && !w.IsDeleted && w.Status == WorkOrderStatus.Completed);

        var overdue = await _context.WorkOrders
            .CountAsync(w => w.TenantId == tenantId && !w.IsDeleted 
                && w.DueDate.HasValue && w.DueDate.Value < DateTime.UtcNow 
                && w.Status != WorkOrderStatus.Completed);

        return Ok(new
        {
            total,
            open,
            assigned,
            inProgress,
            completed,
            overdue
        });
    }
}