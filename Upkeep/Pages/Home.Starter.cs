using Microsoft.JSInterop;
using Stil.Blazor;
using Stil.Blazor.Components;
using Upkeep.Components;
using Upkeep.Models;

namespace Upkeep.Pages;

/// <summary>Ready-made maintenance schedules for a home or a car.</summary>
public partial class Home
{
    private const string StarterDismissedStorageKey = "upkeep-starter-dismissed";
    private bool isStarterDismissed;

    /// <summary>Offered until it is dismissed or the user has a repeating task of their own.</summary>
    private bool ShowStarterOffer => !isStarterDismissed && !categories
        .SelectMany(category => category.SubCategories)
        .SelectMany(subCategory => subCategory.LogEntries)
        .Any(entry => entry.RepeatIntervalValue.HasValue && entry.IsSampleData != true);

    private Task OpenStarter() =>
        Dialogs.OpenAsync<StarterForm>("Färdigt underhållsschema", new Dictionary<string, object?>
        {
            [nameof(StarterForm.OwnAssets)] = categories
                .SelectMany(category => category.Assets)
                .Where(asset => asset.IsSampleData != true)
                .OrderBy(asset => asset.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList(),
            [nameof(StarterForm.Save)] = (Func<StarterChoice, Task<bool>>)AddStarterTasks
        });

    private async Task DismissStarter()
    {
        isStarterDismissed = true;
        try
        {
            await JS.InvokeVoidAsync("localStorage.setItem", StarterDismissedStorageKey, "1");
        }
        catch (JSException)
        {
            // Full storage only means that the offer is shown again next time.
        }
    }

    private async Task<bool> AddStarterTasks(StarterChoice choice)
    {
        var schedule = choice.Schedule;
        var asset = categories.SelectMany(category => category.Assets).FirstOrDefault(item => item.Id == choice.AssetId);
        Category? category = null;
        var isNewCategory = false;
        var isNewAsset = asset is null;
        if (asset is null)
        {
            asset = new SubCategory { Name = choice.AssetName, AssetType = schedule.AssetType, IsSampleData = false };
            category = categories.FirstOrDefault(item => item.Assets.Any(existing => existing.AssetType == schedule.AssetType))
                ?? categories.FirstOrDefault(item => item.Name.Equals(schedule.CategoryName, StringComparison.CurrentCultureIgnoreCase));
            if (category is null)
            {
                category = new Category { Name = schedule.CategoryName, Icon = schedule.CategoryIcon };
                categories.Add(category);
                isNewCategory = true;
            }
            category.SubCategories.Add(asset);
        }

        asset.LogEntries.AddRange(choice.Entries);
        try
        {
            await LogService.SaveCategoriesAsync(categories);
        }
        catch (JSException)
        {
            asset.LogEntries.RemoveAll(choice.Entries.Contains);
            if (isNewAsset)
            {
                category!.SubCategories.Remove(asset);
            }
            if (isNewCategory)
            {
                categories.Remove(category!);
            }
            return false;
        }

        SetBackupMessage($"{choice.Entries.Count} {(choice.Entries.Count == 1 ? "uppgift" : "uppgifter")} lades till i {asset.Name}.");
        StateHasChanged();
        return true;
    }
}
