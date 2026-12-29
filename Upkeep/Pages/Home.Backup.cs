using Upkeep.Models;

namespace Upkeep.Pages;

/// <summary>The reminder to export a backup. Everything is stored in this browser only.</summary>
public partial class Home
{
    private BackupStatus backupStatus = new();

    private bool HasOwnData => debts.Count > 0 || categories.Any(category =>
        !category.IsSampleData ||
        category.SubCategories.Any(subCategory =>
            subCategory.IsSampleData != true ||
            subCategory.LogEntries.Any(entry => entry.IsSampleData != true)));

    private async Task LoadBackupStatus()
    {
        backupStatus = await LogService.GetBackupStatusAsync();
        if (backupStatus is { BackedUpOn: null, ChangedOn: null } && HasOwnData)
        {
            // The data is older than this reminder, so there is no reason to wait.
            backupStatus.ChangedOn = DateOnly.FromDateTime(DateTime.Today).AddDays(-BackupStatus.DaysBeforeFirstBackup);
        }
    }

    private async Task SetBackedUp(DateOnly date)
    {
        backupStatus.BackedUpOn = date;
        backupStatus.ChangedOn = null;
        backupStatus.PostponedUntil = null;
        await LogService.SaveBackupStatusAsync();
    }

    private async Task PostponeBackup()
    {
        backupStatus.PostponedUntil = DateOnly.FromDateTime(DateTime.Today).AddDays(BackupStatus.DaysPostponed);
        await LogService.SaveBackupStatusAsync();
    }
}
