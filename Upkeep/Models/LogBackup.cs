namespace Upkeep.Models;

public sealed class LogBackup
{
    public int FormatVersion { get; set; } = 2;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public List<Category> Categories { get; set; } = [];
}
