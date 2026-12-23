namespace Upkeep.Models;

public sealed class LogBackup
{
    public const int CurrentFormatVersion = 4;

    public int FormatVersion { get; set; } = CurrentFormatVersion;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public List<Category> Categories { get; set; } = [];

    /// <summary>Null in backups from before debts existed. Restoring one of those keeps the current debts.</summary>
    public List<Debt>? Debts { get; set; }
}
