namespace Upkeep.Models;

/// <summary>What is known about the backups of the data in this browser. It is not part of a backup.</summary>
public sealed class BackupStatus
{
    public const int DaysBetweenBackups = 30;

    /// <summary>Someone who has just started gets some days before the first reminder.</summary>
    public const int DaysBeforeFirstBackup = 7;

    public const int DaysPostponed = 7;

    /// <summary>The date of the latest backup, exported or restored here.</summary>
    public DateOnly? BackedUpOn { get; set; }

    /// <summary>When something was first changed after that backup. Null when nothing has been.</summary>
    public DateOnly? ChangedOn { get; set; }

    public DateOnly? PostponedUntil { get; set; }

    public bool IsDue(DateOnly today) =>
        ChangedOn is { } changedOn &&
        !(PostponedUntil > today) &&
        (BackedUpOn is { } backedUpOn
            ? today.DayNumber - backedUpOn.DayNumber > DaysBetweenBackups
            : today.DayNumber - changedOn.DayNumber >= DaysBeforeFirstBackup);
}
