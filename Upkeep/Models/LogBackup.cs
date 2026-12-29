using System.Text.Json.Serialization;

namespace Upkeep.Models;

/// <summary>
/// The backup file. Every version has had the required properties, and without them any other JSON file would be read as an
/// empty backup.
/// </summary>
public sealed class LogBackup
{
    public const int CurrentFormatVersion = 5;

    [JsonRequired]
    public int FormatVersion { get; set; } = CurrentFormatVersion;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    [JsonRequired]
    public List<Category> Categories { get; set; } = [];

    /// <summary>Null in backups from before debts existed. Restoring one of those keeps the current debts.</summary>
    public List<Debt>? Debts { get; set; }

    /// <summary>The images of the lines' photos. Null in backups from before lines existed.</summary>
    public List<StoredPhoto>? LinePhotos { get; set; }
}
