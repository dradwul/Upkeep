using System.Text.Json.Serialization;

namespace Upkeep.Models;

public sealed class LogEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public DateOnly? FollowUpDate { get; set; }

    public bool IsTask { get; set; }

    public bool IsCompleted { get; set; }

    public DateOnly? CompletedDate { get; set; }

    public decimal? RepeatIntervalValue { get; set; }

    public RepeatIntervalUnit RepeatIntervalUnit { get; set; } = RepeatIntervalUnit.Months;

    public Guid? RecurrenceSeriesId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RepeatIntervalMonths { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool? IsSampleData { get; set; }

    public string Notes { get; set; } = string.Empty;

    public string? Brand { get; set; }

    public string? Model { get; set; }

    public string? Specifications { get; set; }

    public decimal? Cost { get; set; }

    public int? Mileage { get; set; }

    public List<LogPhoto> Photos { get; set; } = [];

    public List<LogInstruction> Instructions { get; set; } = [];
}
