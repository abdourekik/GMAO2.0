using Analytics.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Analytics.Infrastructure.Services;

public interface IAnalyticsCalculationService
{
    Task<EquipmentAnalytics> GetEquipmentAnalyticsAsync(Guid tenantId);
    Task<WorkOrderAnalytics> GetWorkOrderAnalyticsAsync(Guid tenantId);
    Task<InventoryAnalytics> GetInventoryAnalyticsAsync(Guid tenantId);
    Task<MaintenanceKPIs> GetMaintenanceKPIsAsync(Guid tenantId);
    Task<DashboardOverview> GetDashboardOverviewAsync(Guid tenantId);
}

public class AnalyticsCalculationService : IAnalyticsCalculationService
{
    private readonly EquipmentReadContext _equipmentContext;
    private readonly WorkOrderReadContext _workOrderContext;
    private readonly InventoryReadContext _inventoryContext;
    private readonly ILogger<AnalyticsCalculationService> _logger;

    public AnalyticsCalculationService(
        EquipmentReadContext equipmentContext,
        WorkOrderReadContext workOrderContext,
        InventoryReadContext inventoryContext,
        ILogger<AnalyticsCalculationService> logger)
    {
        _equipmentContext = equipmentContext;
        _workOrderContext = workOrderContext;
        _inventoryContext = inventoryContext;
        _logger = logger;
    }

    public async Task<EquipmentAnalytics> GetEquipmentAnalyticsAsync(Guid tenantId)
    {
        _logger.LogInformation("Calculating equipment analytics for tenant {TenantId}", tenantId);

        var equipments = await _equipmentContext.Equipments
            .Where(e => e.TenantId == tenantId && !e.IsDeleted)
            .ToListAsync();

        var eqThirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
        var eqFailureCount = equipments.Count(e => e.LastMaintenanceDate.HasValue && e.LastMaintenanceDate.Value >= eqThirtyDaysAgo);
        var eqFailureRate = equipments.Count > 0 ? (double)eqFailureCount / equipments.Count * 100 : 0;
        var eqMtbf = equipments.Count > 0 ? 30.0 / Math.Max(1, eqFailureCount) : 0;

        var eqMonthlyTrend = new List<MonthlyCount>();
        for (int i = 5; i >= 0; i--)
        {
            var mStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-i);
            var mEnd = mStart.AddMonths(1);
            eqMonthlyTrend.Add(new MonthlyCount
            {
                Month = mStart.ToString("MMM yyyy"),
                Count = equipments.Count(e => e.LastMaintenanceDate.HasValue && e.LastMaintenanceDate.Value >= mStart && e.LastMaintenanceDate.Value < mEnd)
            });
        }

        var woForEquipment = await _workOrderContext.WorkOrders
            .Where(w => w.TenantId == tenantId && !w.IsDeleted)
            .ToListAsync();
        var topByWorkOrders = woForEquipment
            .Where(w => !string.IsNullOrEmpty(w.EquipmentName))
            .GroupBy(w => w.EquipmentName)
            .Select(g => new NameCount { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToList();

        return new EquipmentAnalytics
        {
            TotalEquipment = equipments.Count,
            ActiveEquipment = equipments.Count(e => e.Status == "Active"),
            InactiveEquipment = equipments.Count(e => e.Status == "Inactive"),
            MaintenanceEquipment = equipments.Count(e => e.Status == "Maintenance"),
            RetiredEquipment = equipments.Count(e => e.Status == "Retired"),
            EquipmentByCategory = equipments
                .GroupBy(e => e.Category)
                .Select(g => new CategoryCount { Category = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList(),
            AverageAge = equipments
                .Where(e => e.PurchaseDate.HasValue)
                .Select(e => (DateTime.UtcNow - e.PurchaseDate!.Value).TotalDays / 365.25)
                .DefaultIfEmpty(0)
                .Average(),
            FailureRate = eqFailureRate,
            MTBF = eqMtbf,
            MonthlyTrend = eqMonthlyTrend,
            TopByWorkOrders = topByWorkOrders
        };
    }

    public async Task<WorkOrderAnalytics> GetWorkOrderAnalyticsAsync(Guid tenantId)
    {
        _logger.LogInformation("Calculating work order analytics for tenant {TenantId}", tenantId);

        var workOrders = await _workOrderContext.WorkOrders
            .Where(w => w.TenantId == tenantId && !w.IsDeleted)
            .ToListAsync();

        var completedOrders = workOrders.Where(w => w.Status == "Completed").ToList();

        var woMonthlyTrend = new List<MonthlyWorkOrderCount>();
        for (int i = 5; i >= 0; i--)
        {
            var mStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-i);
            var mEnd = mStart.AddMonths(1);
            woMonthlyTrend.Add(new MonthlyWorkOrderCount
            {
                Month = mStart.ToString("MMM yyyy"),
                Created = workOrders.Count(w => w.CreatedAt >= mStart && w.CreatedAt < mEnd),
                Completed = workOrders.Count(w => w.CompletedAt.HasValue && w.CompletedAt.Value >= mStart && w.CompletedAt.Value < mEnd)
            });
        }

        var topEquipmentByWorkOrders = workOrders
            .Where(w => !string.IsNullOrEmpty(w.EquipmentName))
            .GroupBy(w => w.EquipmentName)
            .Select(g => new NameCount { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToList();

        return new WorkOrderAnalytics
        {
            TotalWorkOrders = workOrders.Count,
            OpenWorkOrders = workOrders.Count(w => w.Status == "Open"),
            AssignedWorkOrders = workOrders.Count(w => w.Status == "Assigned"),
            InProgressWorkOrders = workOrders.Count(w => w.Status == "InProgress"),
            CompletedWorkOrders = completedOrders.Count,
            CancelledWorkOrders = workOrders.Count(w => w.Status == "Cancelled"),
            OverdueWorkOrders = workOrders.Count(w => w.Status != "Completed" && w.DueDate < DateTime.UtcNow),
            CompletionRate = workOrders.Count > 0 
                ? (decimal)completedOrders.Count / workOrders.Count * 100 
                : 0,
            AverageCompletionTimeHours = completedOrders
                .Where(w => w.StartedAt.HasValue && w.CompletedAt.HasValue)
                .Select(w => (w.CompletedAt!.Value - w.StartedAt!.Value).TotalHours)
                .DefaultIfEmpty(0)
                .Average(),
            WorkOrdersByPriority = workOrders
                .GroupBy(w => w.Priority)
                .Select(g => new PriorityCount { Priority = g.Key, Count = g.Count() })
                .ToList(),
            WorkOrdersByType = workOrders
                .GroupBy(w => w.Type)
                .Select(g => new TypeCount { Type = g.Key, Count = g.Count() })
                .ToList(),
            MonthlyTrend = woMonthlyTrend,
            TopEquipmentByWorkOrders = topEquipmentByWorkOrders
        };
    }

    public async Task<InventoryAnalytics> GetInventoryAnalyticsAsync(Guid tenantId)
    {
        _logger.LogInformation("Calculating inventory analytics for tenant {TenantId}", tenantId);

        var spareParts = await _inventoryContext.SpareParts
            .Where(s => s.TenantId == tenantId && !s.IsDeleted)
            .ToListAsync();

        var invHealthyCount = spareParts.Count(s => s.QuantityInStock >= s.MinimumStockLevel);
        var invStockHealthPct = spareParts.Count > 0 ? (double)invHealthyCount / spareParts.Count * 100 : 100.0;
        var invLowStockItems = spareParts
            .Where(s => s.QuantityInStock < s.MinimumStockLevel)
            .OrderBy(s => s.QuantityInStock)
            .Take(10)
            .Select(s => new LowStockItem { Name = s.Name, CurrentStock = s.QuantityInStock, MinimumStock = s.MinimumStockLevel })
            .ToList();

        return new InventoryAnalytics
        {
            TotalSpareParts = spareParts.Count,
            TotalInventoryValue = spareParts.Sum(s => s.UnitPrice * s.QuantityInStock),
            LowStockParts = spareParts.Count(s => s.QuantityInStock < s.MinimumStockLevel && s.QuantityInStock > 0),
            OutOfStockParts = spareParts.Count(s => s.QuantityInStock == 0),
            AverageStockLevel = spareParts.DefaultIfEmpty().Average(s => s?.QuantityInStock ?? 0),
            PartsByCategory = spareParts
                .GroupBy(s => s.Category)
                .Select(g => new CategoryCount { Category = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList(),
            LowStockCount = spareParts.Count(s => s.QuantityInStock < s.MinimumStockLevel && s.QuantityInStock > 0),
            StockHealthPercentage = invStockHealthPct,
            LowStockItems = invLowStockItems
        };
    }

    public async Task<MaintenanceKPIs> GetMaintenanceKPIsAsync(Guid tenantId)
    {
        _logger.LogInformation("Calculating maintenance KPIs for tenant {TenantId}", tenantId);

        var workOrders = await _workOrderContext.WorkOrders
            .Where(w => w.TenantId == tenantId && !w.IsDeleted)
            .ToListAsync();

        var completedOrders = workOrders.Where(w => w.Status == "Completed").ToList();

        // Calculate MTBF (Mean Time Between Failures) - in days
        var mtbf = 0.0;
        if (completedOrders.Count > 1)
        {
            var orderedDates = completedOrders
                .Where(w => w.CompletedAt.HasValue)
                .OrderBy(w => w.CompletedAt)
                .Select(w => w.CompletedAt!.Value)
                .ToList();

            if (orderedDates.Count > 1)
            {
                var intervals = new List<double>();
                for (int i = 1; i < orderedDates.Count; i++)
                {
                    intervals.Add((orderedDates[i] - orderedDates[i - 1]).TotalDays);
                }
                mtbf = intervals.Average();
            }
        }

        // Calculate MTTR (Mean Time To Repair) - in hours
        var mttr = completedOrders
            .Where(w => w.StartedAt.HasValue && w.CompletedAt.HasValue)
            .Select(w => (w.CompletedAt!.Value - w.StartedAt!.Value).TotalHours)
            .DefaultIfEmpty(0)
            .Average();

        var preventiveCount = workOrders.Count(w => w.Type == "Preventive");
        var correctiveCount = workOrders.Count(w => w.Type == "Corrective");

        var kpiPreventivePct = workOrders.Count > 0 ? (double)preventiveCount / workOrders.Count * 100 : 0;

        var allEqForKpi = await _equipmentContext.Equipments
            .Where(e => e.TenantId == tenantId && !e.IsDeleted)
            .ToListAsync();
        var maintenanceEqCount = allEqForKpi.Count(e => e.Status == "Maintenance");
        var kpiEquipAvailability = allEqForKpi.Count > 0
            ? 100.0 - ((double)maintenanceEqCount / allEqForKpi.Count * 100)
            : 100.0;

        var kpiThirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
        var kpiCriticalEqCount = workOrders
            .Where(w => w.Priority == "Critical" && w.CreatedAt >= kpiThirtyDaysAgo && !string.IsNullOrEmpty(w.EquipmentName))
            .Select(w => w.EquipmentName)
            .Distinct()
            .Count();

        var kpiSpareParts = await _inventoryContext.SpareParts
            .Where(s => s.TenantId == tenantId && !s.IsDeleted)
            .ToListAsync();
        var kpiHealthyParts = kpiSpareParts.Count(s => s.QuantityInStock >= s.MinimumStockLevel);
        var kpiStockHealth = kpiSpareParts.Count > 0 ? (double)kpiHealthyParts / kpiSpareParts.Count * 100 : 100.0;

        var kpiCompletionRate = workOrders.Count > 0 ? (double)completedOrders.Count / workOrders.Count * 100 : 0;
        var kpiOverallHealth = (kpiCompletionRate * 0.3) + (kpiEquipAvailability * 0.3) + (kpiStockHealth * 0.2) + (kpiPreventivePct * 0.2);

        return new MaintenanceKPIs
        {
            MTBF = mtbf,
            MTTR = mttr,
            PreventiveCount = preventiveCount,
            CorrectiveCount = correctiveCount,
            PreventiveVsCorrectiveRatio = correctiveCount > 0 
                ? (decimal)preventiveCount / correctiveCount 
                : preventiveCount,
            TotalMaintenanceHours = completedOrders.Sum(w => w.ActualHours ?? 0),
            AverageMaintenanceHours = completedOrders.Count > 0
                ? completedOrders.Average(w => w.ActualHours ?? 0)
                : 0,
            PreventivePercentage = kpiPreventivePct,
            EquipmentAvailability = kpiEquipAvailability,
            CriticalEquipmentCount = kpiCriticalEqCount,
            OverallSystemHealth = kpiOverallHealth
        };
    }

    public async Task<DashboardOverview> GetDashboardOverviewAsync(Guid tenantId)
    {
        _logger.LogInformation("Calculating dashboard overview for tenant {TenantId}", tenantId);

        // Execute sequentially: DbContext instances are not thread-safe,
        // and WorkOrderAnalytics + MaintenanceKPIs share the same _workOrderContext.
        var equipment = await GetEquipmentAnalyticsAsync(tenantId);
        var workOrders = await GetWorkOrderAnalyticsAsync(tenantId);
        var inventory = await GetInventoryAnalyticsAsync(tenantId);
        var kpis = await GetMaintenanceKPIsAsync(tenantId);

        return new DashboardOverview
        {
            Equipment = equipment,
            WorkOrders = workOrders,
            Inventory = inventory,
            KPIs = kpis,
            GeneratedAt = DateTime.UtcNow
        };
    }
}

// DTOs for Analytics Results
public class EquipmentAnalytics
{
    public int TotalEquipment { get; set; }
    public int ActiveEquipment { get; set; }
    public int InactiveEquipment { get; set; }
    public int MaintenanceEquipment { get; set; }
    public int RetiredEquipment { get; set; }
    public List<CategoryCount> EquipmentByCategory { get; set; } = new();
    public double AverageAge { get; set; }
    public double FailureRate { get; set; }
    public double MTBF { get; set; }
    public List<MonthlyCount> MonthlyTrend { get; set; } = new();
    public List<NameCount> TopByWorkOrders { get; set; } = new();
}

public class WorkOrderAnalytics
{
    public int TotalWorkOrders { get; set; }
    public int OpenWorkOrders { get; set; }
    public int AssignedWorkOrders { get; set; }
    public int InProgressWorkOrders { get; set; }
    public int CompletedWorkOrders { get; set; }
    public int CancelledWorkOrders { get; set; }
    public int OverdueWorkOrders { get; set; }
    public decimal CompletionRate { get; set; }
    public double AverageCompletionTimeHours { get; set; }
    public List<PriorityCount> WorkOrdersByPriority { get; set; } = new();
    public List<TypeCount> WorkOrdersByType { get; set; } = new();
    public List<MonthlyWorkOrderCount> MonthlyTrend { get; set; } = new();
    public List<NameCount> TopEquipmentByWorkOrders { get; set; } = new();
}

public class InventoryAnalytics
{
    public int TotalSpareParts { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public int LowStockParts { get; set; }
    public int OutOfStockParts { get; set; }
    public double AverageStockLevel { get; set; }
    public List<CategoryCount> PartsByCategory { get; set; } = new();
    public int LowStockCount { get; set; }
    public double StockHealthPercentage { get; set; }
    public List<LowStockItem> LowStockItems { get; set; } = new();
}

public class MaintenanceKPIs
{
    public double MTBF { get; set; } // Mean Time Between Failures (days)
    public double MTTR { get; set; } // Mean Time To Repair (hours)
    public int PreventiveCount { get; set; }
    public int CorrectiveCount { get; set; }
    public decimal PreventiveVsCorrectiveRatio { get; set; }
    public int TotalMaintenanceHours { get; set; }
    public double AverageMaintenanceHours { get; set; }
    public double PreventivePercentage { get; set; }
    public double EquipmentAvailability { get; set; }
    public int CriticalEquipmentCount { get; set; }
    public double OverallSystemHealth { get; set; }
}

public class DashboardOverview
{
    public EquipmentAnalytics Equipment { get; set; } = new();
    public WorkOrderAnalytics WorkOrders { get; set; } = new();
    public InventoryAnalytics Inventory { get; set; } = new();
    public MaintenanceKPIs KPIs { get; set; } = new();
    public DateTime GeneratedAt { get; set; }
}

public class CategoryCount
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class PriorityCount
{
    public string Priority { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class TypeCount
{
    public string Type { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class MonthlyCount { public string Month { get; set; } = ""; public int Count { get; set; } }
public class MonthlyWorkOrderCount { public string Month { get; set; } = ""; public int Created { get; set; } public int Completed { get; set; } }
public class NameCount { public string Name { get; set; } = ""; public int Count { get; set; } }
public class LowStockItem { public string Name { get; set; } = ""; public int CurrentStock { get; set; } public int MinimumStock { get; set; } }
