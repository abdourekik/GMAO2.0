using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Planning.API.Models;
using Planning.Domain.Entities;
using Planning.Domain.Events;
using Planning.Infrastructure.Data;
using Planning.Infrastructure.Jobs;
using Planning.Infrastructure.Messaging;
using System.Security.Claims;

namespace Planning.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ScheduleController : ControllerBase
{
    private readonly PlanningDbContext _context;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ScheduleExecutionJob _executionJob;
    private readonly ILogger<ScheduleController> _logger;

    public ScheduleController(
        PlanningDbContext context,
        IMessagePublisher messagePublisher,
        ScheduleExecutionJob executionJob,
        ILogger<ScheduleController> logger)
    {
        _context = context;
        _messagePublisher = messagePublisher;
        _executionJob = executionJob;
        _logger = logger;
    }

    // GET /api/schedule
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool? isActive,
        [FromQuery] Guid? equipmentId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var tenantId = GetTenantId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var query = _context.MaintenanceSchedules
            .Where(s => s.TenantId == tenantId);

        if (isActive.HasValue)
            query = query.Where(s => s.IsActive == isActive.Value);

        if (equipmentId.HasValue)
            query = query.Where(s => s.EquipmentId == equipmentId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s =>
                s.Title.Contains(search) ||
                s.EquipmentName.Contains(search) ||
                s.WorkOrderTitle.Contains(search));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => ScheduleResponse.FromEntity(s))
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    // GET /api/schedule/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var tenantId = GetTenantId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var now = DateTime.UtcNow;
        var today = now.Date;

        var schedules = await _context.MaintenanceSchedules
            .Where(s => s.TenantId == tenantId)
            .ToListAsync();

        var executedToday = await _context.ScheduleExecutions
            .Where(e => e.TenantId == tenantId && e.ExecutedAt >= today)
            .CountAsync();

        var stats = new ScheduleStatsResponse
        {
            TotalSchedules = schedules.Count,
            ActiveSchedules = schedules.Count(s => s.IsActive),
            InactiveSchedules = schedules.Count(s => !s.IsActive),
            DueForExecution = schedules.Count(s => s.IsActive && s.NextExecutionAt <= now),
            ExecutedToday = executedToday,
            TotalExecutions = schedules.Sum(s => s.ExecutionCount)
        };

        return Ok(stats);
    }

    // GET /api/schedule/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var tenantId = GetTenantId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var schedule = await _context.MaintenanceSchedules
            .FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);

        if (schedule == null)
            return NotFound(new { message = $"Schedule {id} not found" });

        return Ok(ScheduleResponse.FromEntity(schedule));
    }

    // POST /api/schedule
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateScheduleRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var schedule = new MaintenanceSchedule
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Title = request.Title,
            Description = request.Description ?? string.Empty,
            EquipmentId = request.EquipmentId,
            EquipmentName = request.EquipmentName,
            ScheduleType = request.ScheduleType,
            RecurrencePattern = request.RecurrencePattern,
            RecurrenceInterval = request.RecurrenceInterval,
            CronExpression = request.CronExpression,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            UsageTriggerHours = request.UsageTriggerHours,
            UsageTriggerCycles = request.UsageTriggerCycles,
            WorkOrderTitle = request.WorkOrderTitle,
            WorkOrderDescription = request.WorkOrderDescription ?? string.Empty,
            DefaultPriority = request.DefaultPriority,
            DefaultType = request.DefaultType,
            EstimatedHours = request.EstimatedHours,
            DefaultAssigneeId = request.DefaultAssigneeId,
            DefaultAssigneeName = request.DefaultAssigneeName,
            IsActive = true,
            NextExecutionAt = request.StartDate,
            ExecutionCount = 0,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _context.MaintenanceSchedules.Add(schedule);
        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("schedule.created", new ScheduleCreatedEvent
        {
            ScheduleId = schedule.Id,
            Title = schedule.Title,
            EquipmentId = schedule.EquipmentId,
            EquipmentName = schedule.EquipmentName,
            TenantId = schedule.TenantId,
            CreatedAt = schedule.CreatedAt
        });

        _logger.LogInformation("Schedule {ScheduleId} created by {UserId}", schedule.Id, userId);

        return CreatedAtAction(nameof(GetById), new { id = schedule.Id }, ScheduleResponse.FromEntity(schedule));
    }

    // PUT /api/schedule/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateScheduleRequest request)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var schedule = await _context.MaintenanceSchedules
            .FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);

        if (schedule == null)
            return NotFound(new { message = $"Schedule {id} not found" });

        if (request.Title != null) schedule.Title = request.Title;
        if (request.Description != null) schedule.Description = request.Description;
        if (request.ScheduleType.HasValue) schedule.ScheduleType = request.ScheduleType.Value;
        if (request.RecurrencePattern.HasValue) schedule.RecurrencePattern = request.RecurrencePattern.Value;
        if (request.RecurrenceInterval.HasValue) schedule.RecurrenceInterval = request.RecurrenceInterval.Value;
        if (request.CronExpression != null) schedule.CronExpression = request.CronExpression;
        if (request.EndDate.HasValue) schedule.EndDate = request.EndDate;
        if (request.UsageTriggerHours.HasValue) schedule.UsageTriggerHours = request.UsageTriggerHours;
        if (request.UsageTriggerCycles.HasValue) schedule.UsageTriggerCycles = request.UsageTriggerCycles;
        if (request.WorkOrderTitle != null) schedule.WorkOrderTitle = request.WorkOrderTitle;
        if (request.WorkOrderDescription != null) schedule.WorkOrderDescription = request.WorkOrderDescription;
        if (request.DefaultPriority.HasValue) schedule.DefaultPriority = request.DefaultPriority.Value;
        if (request.DefaultType.HasValue) schedule.DefaultType = request.DefaultType.Value;
        if (request.EstimatedHours.HasValue) schedule.EstimatedHours = request.EstimatedHours.Value;
        if (request.DefaultAssigneeId.HasValue) schedule.DefaultAssigneeId = request.DefaultAssigneeId;
        if (request.DefaultAssigneeName != null) schedule.DefaultAssigneeName = request.DefaultAssigneeName;

        schedule.UpdatedAt = DateTime.UtcNow;
        schedule.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Schedule {ScheduleId} updated by {UserId}", schedule.Id, userId);

        return Ok(ScheduleResponse.FromEntity(schedule));
    }

    // DELETE /api/schedule/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var schedule = await _context.MaintenanceSchedules
            .FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);

        if (schedule == null)
            return NotFound(new { message = $"Schedule {id} not found" });

        schedule.IsDeleted = true;
        schedule.IsActive = false;
        schedule.UpdatedAt = DateTime.UtcNow;
        schedule.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Schedule {ScheduleId} deleted (soft) by {UserId}", id, userId);

        return NoContent();
    }

    // POST /api/schedule/{id}/activate
    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var schedule = await _context.MaintenanceSchedules
            .FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);

        if (schedule == null)
            return NotFound(new { message = $"Schedule {id} not found" });

        if (schedule.IsActive)
            return BadRequest(new { message = "Schedule is already active" });

        schedule.IsActive = true;
        schedule.UpdatedAt = DateTime.UtcNow;
        schedule.UpdatedBy = userId;

        // Reset next execution if it's in the past
        if (!schedule.NextExecutionAt.HasValue || schedule.NextExecutionAt < DateTime.UtcNow)
            schedule.NextExecutionAt = DateTime.UtcNow.AddMinutes(1);

        await _context.SaveChangesAsync();

        _logger.LogInformation("Schedule {ScheduleId} activated by {UserId}", id, userId);

        return Ok(new { message = "Schedule activated successfully", scheduleId = id });
    }

    // POST /api/schedule/{id}/deactivate
    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var schedule = await _context.MaintenanceSchedules
            .FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);

        if (schedule == null)
            return NotFound(new { message = $"Schedule {id} not found" });

        if (!schedule.IsActive)
            return BadRequest(new { message = "Schedule is already inactive" });

        schedule.IsActive = false;
        schedule.UpdatedAt = DateTime.UtcNow;
        schedule.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Schedule {ScheduleId} deactivated by {UserId}", id, userId);

        return Ok(new { message = "Schedule deactivated successfully", scheduleId = id });
    }

    // POST /api/schedule/{id}/execute
    [HttpPost("{id:guid}/execute")]
    public async Task<IActionResult> ExecuteManually(Guid id)
    {
        var tenantId = GetTenantId();
        var userId = GetUserId();
        if (tenantId == Guid.Empty) return Unauthorized();

        var schedule = await _context.MaintenanceSchedules
            .FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);

        if (schedule == null)
            return NotFound(new { message = $"Schedule {id} not found" });

        // Force the schedule to be due now and execute
        var originalNextExecution = schedule.NextExecutionAt;
        schedule.NextExecutionAt = DateTime.UtcNow.AddMinutes(-1);

        try
        {
            await _executionJob.ExecuteDueSchedulesAsync();

            _logger.LogInformation("Schedule {ScheduleId} manually triggered by {UserId}", id, userId);

            return Ok(new { message = "Schedule executed successfully", scheduleId = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to manually execute schedule {ScheduleId}", id);
            schedule.NextExecutionAt = originalNextExecution;
            await _context.SaveChangesAsync();
            return StatusCode(500, new { message = "Failed to execute schedule", error = ex.Message });
        }
    }

    // GET /api/schedule/health
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", service = "PlanningService", timestamp = DateTime.UtcNow });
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
}
