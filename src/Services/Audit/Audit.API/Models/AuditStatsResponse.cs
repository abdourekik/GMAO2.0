namespace Audit.API.Models;

public class AuditStatsResponse
{
    public long TotalLogs { get; set; }
    public Dictionary<string, long> ByAction { get; set; } = new();
    public Dictionary<string, long> ByEntityType { get; set; } = new();
    public Dictionary<string, long> ByUser { get; set; } = new();
    public DateTime? OldestEntry { get; set; }
    public DateTime? NewestEntry { get; set; }
}

public class SecurityStatsResponse
{
    public long TotalEvents { get; set; }
    public Dictionary<string, long> ByEventType { get; set; } = new();
    public Dictionary<string, long> BySeverity { get; set; } = new();
    public long CriticalCount { get; set; }
    public long RequiresActionCount { get; set; }
}
