using System.Globalization;

namespace Upkeep.Models;

/// <summary>Date calculations and labels for repeating tasks.</summary>
public static class RepeatInterval
{
    private static readonly CultureInfo SwedishCulture = CultureInfo.GetCultureInfo("sv-SE");
    private const int MaxDays = 36500;
    private const int MaxWeeks = 5200;
    private const int MaxMonths = 1200;
    private const int MaxYears = 100;

    /// <summary>No interval is valid too. Years can be given in quarters.</summary>
    public static bool IsValid(decimal? value, RepeatIntervalUnit unit) => value is not { } interval || interval > 0 && unit switch
    {
        RepeatIntervalUnit.Days => interval <= MaxDays && decimal.Truncate(interval) == interval,
        RepeatIntervalUnit.Weeks => interval <= MaxWeeks && decimal.Truncate(interval) == interval,
        RepeatIntervalUnit.Months => interval <= MaxMonths && decimal.Truncate(interval) == interval,
        RepeatIntervalUnit.Years => interval is >= 0.25m and <= MaxYears && decimal.Truncate(interval * 12) == interval * 12,
        _ => false
    };

    private static DateOnly Add(DateOnly date, decimal value, RepeatIntervalUnit unit) =>
        unit switch
        {
            RepeatIntervalUnit.Days => date.AddDays(decimal.ToInt32(value)),
            RepeatIntervalUnit.Weeks => date.AddDays(decimal.ToInt32(value) * 7),
            RepeatIntervalUnit.Months => date.AddMonths(decimal.ToInt32(value)),
            RepeatIntervalUnit.Years => date.AddMonths(decimal.ToInt32(value * 12)),
            _ => throw new InvalidDataException("Händelsen har en ogiltig upprepningsenhet.")
        };

    /// <summary>The first such weekday on or after the date, or the date itself without a weekday.</summary>
    public static DateOnly OnWeekday(DateOnly date, DayOfWeek? weekday) =>
        weekday is { } day ? date.AddDays(((int)day - (int)date.DayOfWeek + 7) % 7) : date;

    /// <summary>
    /// The next date if the task is completed today. An overdue task counts from today, not from its due date, unless it has
    /// a weekday: then it is the next date of its schedule.
    /// </summary>
    public static DateOnly? Next(LogEntry entry, DateOnly today) =>
        NextFrom(entry, today) is { } from ? OnWeekday(from, entry.RepeatWeekday) : null;

    /// <summary>The date <see cref="Next"/> gives before it is moved to the weekday.</summary>
    public static DateOnly? NextFrom(LogEntry entry, DateOnly today)
    {
        if (entry.RepeatIntervalValue is not { } value)
        {
            return null;
        }

        var latest = entry.FollowUpDate is { } dueDate && dueDate > today ? dueDate : today;
        if (entry.RepeatWeekday is null)
        {
            return Add(latest, value, entry.RepeatIntervalUnit);
        }

        var from = entry.RepeatFrom ?? entry.FollowUpDate ?? today;
        do
        {
            from = Add(from, value, entry.RepeatIntervalUnit);
        }
        while (OnWeekday(from, entry.RepeatWeekday) <= latest);
        return from;
    }

    /// <summary>The dates a task falls on up to and including <paramref name="last"/>: its due date and the coming repeats.</summary>
    public static IEnumerable<DateOnly> Dates(LogEntry entry, DateOnly today, DateOnly last)
    {
        if (entry.FollowUpDate is not { } dueDate || dueDate > last)
        {
            yield break;
        }

        yield return dueDate;

        var next = NextFrom(entry, today);
        while (next is { } from && OnWeekday(from, entry.RepeatWeekday) is var date && date <= last)
        {
            yield return date;
            var following = Add(from, entry.RepeatIntervalValue!.Value, entry.RepeatIntervalUnit);
            next = following > from ? following : null;
        }
    }

    /// <summary>
    /// The events a calendar file needs for the task, each with the rule it repeats by. The few schedules that no rule can
    /// describe give one event for each date up to <paramref name="last"/>.
    /// </summary>
    public static IEnumerable<(DateOnly Date, string? Rule)> CalendarEvents(LogEntry entry, DateOnly today, DateOnly last)
    {
        var dueDate = entry.FollowUpDate!.Value;
        var from = entry.RepeatFrom ?? dueDate;
        if (entry.RepeatIntervalValue is null)
        {
            return [(dueDate, null)];
        }
        if (OnWeekday(from, entry.RepeatWeekday) == dueDate)
        {
            if (CalendarRule(entry, from) is { } rule)
            {
                return [(dueDate, rule)];
            }
        }
        else if (NextFrom(entry, today) is { } next && CalendarRule(entry, next) is { } rule)
        {
            // This time it is on a day of its own, and after that it is back on its weekday.
            return [(dueDate, null), (OnWeekday(next, entry.RepeatWeekday), rule)];
        }

        return Dates(entry, today, last > dueDate ? last : dueDate).Select(date => (date, (string?)null));
    }

    private static string? CalendarRule(LogEntry entry, DateOnly from)
    {
        var value = entry.RepeatIntervalValue!.Value;
        var (frequency, interval) = entry.RepeatIntervalUnit switch
        {
            RepeatIntervalUnit.Days => ("DAILY", value),
            RepeatIntervalUnit.Weeks => ("WEEKLY", value),
            RepeatIntervalUnit.Months => ("MONTHLY", value),
            RepeatIntervalUnit.Years when entry.RepeatWeekday is null && decimal.Truncate(value) == value => ("YEARLY", value),
            RepeatIntervalUnit.Years => ("MONTHLY", value * 12),
            _ => throw new InvalidDataException("Händelsen har en ogiltig upprepningsenhet.")
        };
        var rule = $"RRULE:FREQ={frequency};INTERVAL={decimal.ToInt32(interval)}";
        if (entry.RepeatWeekday is not { } weekday)
        {
            return rule;
        }

        rule += $";BYDAY={weekday.ToString()[..2].ToUpperInvariant()}";
        // The weekday falls on one of seven days in a row. A rule can only name them when they are all in the same month.
        return entry.RepeatIntervalUnit == RepeatIntervalUnit.Weeks ? rule
            : from.Day <= 22 ? $"{rule};BYMONTHDAY={string.Join(',', Enumerable.Range(from.Day, 7))}"
            : null;
    }

    /// <summary>For example "Varje år", "Varannan tisdag" or "Var 6:e månad på en söndag".</summary>
    public static string Label(LogEntry entry)
    {
        var value = entry.RepeatIntervalValue!.Value;
        var unit = entry.RepeatIntervalUnit;
        if (unit == RepeatIntervalUnit.Years && decimal.Truncate(value) != value)
        {
            value *= 12;
            unit = RepeatIntervalUnit.Months;
        }

        var count = decimal.ToInt32(value);
        var weekday = entry.RepeatWeekday is { } day ? SwedishCulture.DateTimeFormat.GetDayName(day) : null;
        var (name, isNeuter) = unit switch
        {
            RepeatIntervalUnit.Days => ("dag", false),
            RepeatIntervalUnit.Weeks => (weekday ?? "vecka", false),
            RepeatIntervalUnit.Months => ("månad", false),
            RepeatIntervalUnit.Years => ("år", true),
            _ => throw new InvalidDataException("Händelsen har en ogiltig upprepningsenhet.")
        };
        var label = count switch
        {
            1 => $"Varje {name}",
            2 => $"{(isNeuter ? "Vartannat" : "Varannan")} {name}",
            _ => $"{(isNeuter ? "Vart" : "Var")} {count}:{(count % 10 is 1 or 2 && count % 100 is not (11 or 12) ? "a" : "e")} {name}"
        };
        return weekday is null || unit == RepeatIntervalUnit.Weeks ? label : $"{label} på en {weekday}";
    }
}
