using System.ComponentModel.DataAnnotations;
using Upkeep.Models;

namespace Upkeep.Components;

/// <summary>What is written in the form for a task or an event.</summary>
public sealed class EntryInput : IValidatableObject
{
    /// <summary>An asset, or a category for its own tasks.</summary>
    public Guid DestinationId { get; set; }

    /// <summary>The day it was done, or for an open task the day it was added.</summary>
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public bool IsTask { get; set; }

    public bool IsCompleted { get; set; }

    public DateOnly? FollowUpDate { get; set; }

    /// <summary>The user has chosen to give a date of their own, or the next date of a repeating task.</summary>
    public bool IsFollowUpDateRequired { get; set; }

    public decimal? RepeatIntervalValue { get; set; }

    public RepeatIntervalUnit RepeatIntervalUnit { get; set; } = RepeatIntervalUnit.Months;

    public DayOfWeek? RepeatWeekday { get; set; }

    /// <summary>See <see cref="LogEntry.RepeatFrom"/>. Used for as long as the date is <see cref="UnchangedDate"/>.</summary>
    public DateOnly? RepeatFrom { get; set; }

    /// <summary>The date the task already has. Null when it is new or gets another weekday.</summary>
    public DateOnly? UnchangedDate { get; set; }

    /// <summary>The user has chosen to give an interval of their own.</summary>
    public bool IsRepeatIntervalRequired { get; set; }

    [StringLength(100, ErrorMessage = "Skriv högst 100 tecken.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Anteckningen får vara högst 2 000 tecken.")]
    public string Notes { get; set; } = string.Empty;

    [StringLength(80, ErrorMessage = "Märket får vara högst 80 tecken.")]
    public string Brand { get; set; } = string.Empty;

    [StringLength(80, ErrorMessage = "Modellen får vara högst 80 tecken.")]
    public string Model { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Specifikationerna får vara högst 300 tecken.")]
    public string Specifications { get; set; } = string.Empty;

    [Range(0, 100000000, ErrorMessage = "Ange en giltig kostnad.")]
    public decimal? Cost { get; set; }

    [Range(0, 10000000, ErrorMessage = "Ange ett giltigt mätarvärde.")]
    public int? Mileage { get; set; }

    public List<LogPhoto> Photos { get; set; } = [];

    public List<LogInstruction> Instructions { get; set; } = [];

    /// <summary>It is something that remains to be done.</summary>
    public bool IsOpen => IsTask && !IsCompleted;

    /// <summary>Sets when the task is due and how it repeats. With a new date or weekday it is moved to the weekday.</summary>
    public void ApplySchedule(LogEntry entry)
    {
        var isRepeating = IsTask && FollowUpDate.HasValue && RepeatIntervalValue.HasValue;
        var weekday = isRepeating && RepeatIntervalUnit != RepeatIntervalUnit.Days ? RepeatWeekday : null;
        var isUnchanged = FollowUpDate == UnchangedDate;
        entry.RepeatIntervalValue = isRepeating ? RepeatIntervalValue : null;
        entry.RepeatIntervalUnit = RepeatIntervalUnit;
        entry.RepeatWeekday = weekday;
        entry.RepeatFrom = weekday is null ? null : isUnchanged ? RepeatFrom ?? FollowUpDate : FollowUpDate;
        entry.FollowUpDate = !IsTask ? null
            : FollowUpDate is { } date && !isUnchanged ? RepeatInterval.OnWeekday(date, weekday)
            : FollowUpDate;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            yield return new(IsOpen ? "Skriv vad som ska göras." : "Skriv vad du har gjort.", [nameof(Title)]);
        }
        if (IsOpen && IsFollowUpDateRequired && FollowUpDate is null)
        {
            yield return new("Välj ett datum.", [nameof(FollowUpDate)]);
        }
        if (IsOpen && FollowUpDate.HasValue && (IsRepeatIntervalRequired && RepeatIntervalValue is null ||
            !RepeatInterval.IsValid(RepeatIntervalValue, RepeatIntervalUnit)))
        {
            yield return new(RepeatIntervalUnit == RepeatIntervalUnit.Years
                ? "Skriv hur många år, i steg om 0,25."
                : "Skriv ett helt antal, minst 1.", [nameof(RepeatIntervalValue)]);
        }
    }
}
