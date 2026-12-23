using System.Text.Json.Serialization;

namespace Upkeep.Models;

public enum DebtDirection
{
    IOwe = 0,
    OwedToMe = 1
}

public enum DebtPriority
{
    Low = 0,
    Normal = 1,
    High = 2
}

/// <summary>Money I owe someone, or that someone owes me.</summary>
public sealed class Debt
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DebtDirection Direction { get; set; }

    public string Person { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Note { get; set; } = string.Empty;

    public DebtPriority Priority { get; set; } = DebtPriority.Normal;

    public DateOnly CreatedDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    /// <summary>From this day the overview reminds about the debt, until it is paid.</summary>
    public DateOnly? ReminderDate { get; set; }

    /// <summary>The day it was paid back, or null while it is open.</summary>
    public DateOnly? PaidDate { get; set; }

    [JsonIgnore]
    public bool IsPaid => PaidDate.HasValue;

    public bool IsDue(DateOnly today) => !IsPaid && ReminderDate <= today;
}
