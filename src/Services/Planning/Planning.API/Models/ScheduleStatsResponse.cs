namespace Planning.API.Models;

public class ScheduleStatsResponse
{
    public int TotalSchedules { get; set; }
    public int ActiveSchedules { get; set; }
    public int InactiveSchedules { get; set; }
    public int DueForExecution { get; set; }
    public int ExecutedToday { get; set; }
    public int TotalExecutions { get; set; }
}
