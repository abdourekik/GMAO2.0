using Planning.Domain.Entities;
using Planning.Domain.Enums;

namespace Planning.Domain.Scheduling;

/// <summary>
/// Works out when a maintenance schedule is next due.
///
/// This lives in the domain layer rather than inside the Hangfire job so the
/// recurrence rules can be exercised without a database, a job scheduler or a
/// message broker — they are the part of scheduling that is worth testing.
/// </summary>
public static class RecurrenceCalculator
{
    /// <summary>
    /// The next execution date for <paramref name="schedule"/>, or <c>null</c>
    /// when the pattern does not describe a fixed interval.
    /// </summary>
    /// <remarks>
    /// A schedule that has never run is due at its <see cref="MaintenanceSchedule.StartDate"/>.
    /// Afterwards each occurrence is measured from the previous execution, so a
    /// late run pushes the following one out by the same amount rather than
    /// letting occurrences pile up.
    ///
    /// Two deliberate limitations, carried over unchanged from the job this was
    /// extracted from:
    /// <list type="bullet">
    /// <item><description><see cref="RecurrencePattern.Custom"/> returns <c>null</c>.
    /// It is meant to carry a cron expression and no cron parser is wired up yet.</description></item>
    /// <item><description><see cref="MaintenanceSchedule.EndDate"/> is not consulted,
    /// so a schedule keeps producing dates past the end of its window. Callers
    /// decide whether to stop.</description></item>
    /// </list>
    /// </remarks>
    public static DateTime? NextExecution(MaintenanceSchedule schedule)
    {
        ArgumentNullException.ThrowIfNull(schedule);

        if (schedule.LastExecutedAt is null)
        {
            return schedule.StartDate;
        }

        return NextExecution(
            schedule.RecurrencePattern,
            schedule.RecurrenceInterval,
            schedule.LastExecutedAt.Value);
    }

    /// <summary>
    /// Advances <paramref name="lastExecution"/> by one occurrence of
    /// <paramref name="pattern"/> repeated <paramref name="interval"/> times.
    /// </summary>
    public static DateTime? NextExecution(
        RecurrencePattern pattern,
        int interval,
        DateTime lastExecution) => pattern switch
    {
        RecurrencePattern.Daily     => lastExecution.AddDays(interval),
        RecurrencePattern.Weekly    => lastExecution.AddDays(7 * interval),
        RecurrencePattern.Monthly   => lastExecution.AddMonths(interval),
        RecurrencePattern.Quarterly => lastExecution.AddMonths(3 * interval),
        RecurrencePattern.Yearly    => lastExecution.AddYears(interval),
        _ => null
    };
}
