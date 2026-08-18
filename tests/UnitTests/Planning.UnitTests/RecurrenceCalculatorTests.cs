using Planning.Domain.Entities;
using Planning.Domain.Enums;
using Planning.Domain.Scheduling;
using Xunit;

namespace Planning.UnitTests;

/// <summary>
/// Covers the rules that decide when a preventive-maintenance schedule next
/// comes due. These are worth pinning down: a schedule that drifts or stalls
/// silently produces the wrong work orders for months before anyone notices.
/// </summary>
public class RecurrenceCalculatorTests
{
    private static MaintenanceSchedule Schedule(
        RecurrencePattern pattern = RecurrencePattern.Monthly,
        int interval = 1,
        DateTime? startDate = null,
        DateTime? lastExecutedAt = null) => new()
    {
        Title = "Test schedule",
        RecurrencePattern = pattern,
        RecurrenceInterval = interval,
        StartDate = startDate ?? new DateTime(2026, 1, 1),
        LastExecutedAt = lastExecutedAt
    };

    // --- first occurrence -------------------------------------------------

    [Fact]
    public void Schedule_that_has_never_run_is_first_due_on_its_start_date()
    {
        var schedule = Schedule(startDate: new DateTime(2026, 3, 15), lastExecutedAt: null);

        Assert.Equal(new DateTime(2026, 3, 15), RecurrenceCalculator.NextExecution(schedule));
    }

    [Fact]
    public void First_occurrence_ignores_the_recurrence_pattern()
    {
        // Before the first run there is nothing to advance from, so every
        // pattern lands on the start date.
        foreach (var pattern in Enum.GetValues<RecurrencePattern>())
        {
            var schedule = Schedule(pattern, startDate: new DateTime(2026, 3, 15));

            Assert.Equal(new DateTime(2026, 3, 15), RecurrenceCalculator.NextExecution(schedule));
        }
    }

    // --- interval arithmetic ----------------------------------------------

    [Theory]
    [InlineData(RecurrencePattern.Daily,     1, "2026-03-16")]
    [InlineData(RecurrencePattern.Daily,     10, "2026-03-25")]
    [InlineData(RecurrencePattern.Weekly,    1, "2026-03-22")]
    [InlineData(RecurrencePattern.Weekly,    2, "2026-03-29")]
    [InlineData(RecurrencePattern.Monthly,   1, "2026-04-15")]
    [InlineData(RecurrencePattern.Monthly,   6, "2026-09-15")]
    [InlineData(RecurrencePattern.Quarterly, 1, "2026-06-15")]
    [InlineData(RecurrencePattern.Quarterly, 2, "2026-09-15")]
    [InlineData(RecurrencePattern.Yearly,    1, "2027-03-15")]
    [InlineData(RecurrencePattern.Yearly,    3, "2029-03-15")]
    public void Each_pattern_advances_from_the_last_execution(
        RecurrencePattern pattern, int interval, string expected)
    {
        var lastRun = new DateTime(2026, 3, 15);

        var next = RecurrenceCalculator.NextExecution(pattern, interval, lastRun);

        Assert.Equal(DateTime.Parse(expected), next);
    }

    [Fact]
    public void Quarterly_is_three_months_not_ninety_days()
    {
        // The distinction matters across months of unequal length. Picking a
        // quarter that spans two 31-day months: 15 March plus three months is
        // 15 June, but 15 March plus 90 days is 13 June.
        var lastRun = new DateTime(2026, 3, 15);

        var next = RecurrenceCalculator.NextExecution(RecurrencePattern.Quarterly, 1, lastRun);

        Assert.Equal(new DateTime(2026, 6, 15), next);
        Assert.NotEqual(lastRun.AddDays(90), next);
    }

    [Fact]
    public void Time_of_day_is_carried_over_to_the_next_occurrence()
    {
        var lastRun = new DateTime(2026, 3, 15, 6, 30, 0);

        var next = RecurrenceCalculator.NextExecution(RecurrencePattern.Daily, 1, lastRun);

        Assert.Equal(new DateTime(2026, 3, 16, 6, 30, 0), next);
    }

    // --- calendar edges ---------------------------------------------------

    [Fact]
    public void Monthly_from_a_month_end_clamps_to_the_shorter_month()
    {
        // 31 January + 1 month has no 31st to land on.
        var next = RecurrenceCalculator.NextExecution(
            RecurrencePattern.Monthly, 1, new DateTime(2026, 1, 31));

        Assert.Equal(new DateTime(2026, 2, 28), next);
    }

    [Fact]
    public void Monthly_schedules_starting_at_a_month_end_drift_earlier_permanently()
    {
        // Because each occurrence is measured from the previous execution, the
        // clamp above is not recovered from: a "last day of the month" schedule
        // becomes a "28th of the month" schedule after passing February.
        // Documented rather than fixed — fixing it means anchoring occurrences
        // to the start date instead of the last execution.
        var jan = new DateTime(2026, 1, 31);

        var feb = RecurrenceCalculator.NextExecution(RecurrencePattern.Monthly, 1, jan)!.Value;
        var mar = RecurrenceCalculator.NextExecution(RecurrencePattern.Monthly, 1, feb)!.Value;

        Assert.Equal(new DateTime(2026, 2, 28), feb);
        Assert.Equal(new DateTime(2026, 3, 28), mar);
    }

    [Fact]
    public void Yearly_from_a_leap_day_falls_back_to_the_28th()
    {
        var next = RecurrenceCalculator.NextExecution(
            RecurrencePattern.Yearly, 1, new DateTime(2024, 2, 29));

        Assert.Equal(new DateTime(2025, 2, 28), next);
    }

    [Fact]
    public void Quarterly_crossing_a_year_boundary_lands_in_the_next_year()
    {
        var next = RecurrenceCalculator.NextExecution(
            RecurrencePattern.Quarterly, 1, new DateTime(2026, 11, 30));

        Assert.Equal(new DateTime(2027, 2, 28), next);
    }

    // --- patterns with no fixed interval ----------------------------------

    [Fact]
    public void Custom_pattern_has_no_next_date_until_a_cron_parser_exists()
    {
        var next = RecurrenceCalculator.NextExecution(
            RecurrencePattern.Custom, 1, new DateTime(2026, 3, 15));

        Assert.Null(next);
    }

    [Fact]
    public void Custom_pattern_returns_null_even_when_the_schedule_has_run_before()
    {
        var schedule = Schedule(
            RecurrencePattern.Custom,
            lastExecutedAt: new DateTime(2026, 3, 15));

        Assert.Null(RecurrenceCalculator.NextExecution(schedule));
    }

    // --- known gaps, pinned so a change to them is a deliberate one --------

    [Fact]
    public void An_interval_of_zero_never_advances_the_schedule()
    {
        // A schedule saved with interval 0 stays permanently due, so the
        // execution job regenerates a work order on every pass. Nothing
        // currently rejects a 0 interval at the API boundary.
        var lastRun = new DateTime(2026, 3, 15);

        var next = RecurrenceCalculator.NextExecution(RecurrencePattern.Daily, 0, lastRun);

        Assert.Equal(lastRun, next);
    }

    [Fact]
    public void Occurrences_are_produced_past_the_schedules_end_date()
    {
        // EndDate is stored on MaintenanceSchedule but is not consulted here,
        // so the calculator keeps producing dates beyond the window. Callers
        // are responsible for stopping.
        var schedule = Schedule(
            RecurrencePattern.Monthly,
            lastExecutedAt: new DateTime(2026, 3, 15));
        schedule.EndDate = new DateTime(2026, 3, 20);

        Assert.Equal(new DateTime(2026, 4, 15), RecurrenceCalculator.NextExecution(schedule));
    }

    [Fact]
    public void A_null_schedule_is_rejected_rather_than_dereferenced()
    {
        Assert.Throws<ArgumentNullException>(() => RecurrenceCalculator.NextExecution(null!));
    }
}
