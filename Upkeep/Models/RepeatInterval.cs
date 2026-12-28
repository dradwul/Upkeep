namespace Upkeep.Models;

/// <summary>Date calculations and labels for repeating tasks.</summary>
public static class RepeatInterval
{
    private const int MaxDays = 36500;
    private const int MaxMonths = 1200;
    private const int MaxYears = 100;

    /// <summary>No interval is valid too. Years can be given in quarters.</summary>
    public static bool IsValid(decimal? value, RepeatIntervalUnit unit) => value is not { } interval || interval > 0 && unit switch
    {
        RepeatIntervalUnit.Days => interval <= MaxDays && decimal.Truncate(interval) == interval,
        RepeatIntervalUnit.Months => interval <= MaxMonths && decimal.Truncate(interval) == interval,
        RepeatIntervalUnit.Years => interval is >= 0.25m and <= MaxYears && decimal.Truncate(interval * 12) == interval * 12,
        _ => false
    };

    public static DateOnly Add(DateOnly date, decimal value, RepeatIntervalUnit unit) =>
        unit switch
        {
            RepeatIntervalUnit.Days => date.AddDays(decimal.ToInt32(value)),
            RepeatIntervalUnit.Months => date.AddMonths(decimal.ToInt32(value)),
            RepeatIntervalUnit.Years => date.AddMonths(decimal.ToInt32(value * 12)),
            _ => throw new InvalidDataException("Händelsen har en ogiltig upprepningsenhet.")
        };

    /// <summary>The next date if the task is completed today: an overdue task counts from today, not from its due date.</summary>
    public static DateOnly? Next(LogEntry entry, DateOnly today) =>
        entry.RepeatIntervalValue is { } value
            ? Add(entry.FollowUpDate is { } dueDate && dueDate > today ? dueDate : today, value, entry.RepeatIntervalUnit)
            : null;

    /// <summary>The dates a task falls on up to and including <paramref name="last"/>: its due date and the coming repeats.</summary>
    public static IEnumerable<DateOnly> Dates(LogEntry entry, DateOnly today, DateOnly last)
    {
        if (entry.FollowUpDate is not { } dueDate || dueDate > last)
        {
            yield break;
        }

        yield return dueDate;

        var next = Next(entry, today);
        while (next is { } date && date <= last)
        {
            yield return date;
            var following = Add(date, entry.RepeatIntervalValue!.Value, entry.RepeatIntervalUnit);
            next = following > date ? following : null;
        }
    }

    /// <summary>For example "Varje år", "Varannan månad" or "Var 6:e månad".</summary>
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
        var (name, isNeuter) = unit switch
        {
            RepeatIntervalUnit.Days => ("dag", false),
            RepeatIntervalUnit.Months => ("månad", false),
            RepeatIntervalUnit.Years => ("år", true),
            _ => throw new InvalidDataException("Händelsen har en ogiltig upprepningsenhet.")
        };
        return count switch
        {
            1 => $"Varje {name}",
            2 => $"{(isNeuter ? "Vartannat" : "Varannan")} {name}",
            _ => $"{(isNeuter ? "Vart" : "Var")} {count}:{(count % 10 is 1 or 2 && count % 100 is not (11 or 12) ? "a" : "e")} {name}"
        };
    }
}
