using System.Text.Json;
using Microsoft.JSInterop;
using Upkeep.Models;

namespace Upkeep.Services;

public sealed class LocalStorageLogService(IJSRuntime jsRuntime) : ILogService
{
    private const string StorageKey = "upkeep-data";
    private const string DebtsStorageKey = "upkeep-debts";
    private const string BackupStorageKey = "upkeep-backup";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private BackupStatus? backupStatus;

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync()
    {
        var storedData = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        if (storedData is not null)
        {
            var categories = JsonSerializer.Deserialize<List<Category>>(storedData, JsonOptions)
                ?? throw new InvalidDataException("Upkeep data in local storage could not be read.");
            if (UpgradeSampleDataMarkers(categories))
            {
                await StoreAsync(StorageKey, categories);
            }
            return categories;
        }

        var sampleCategories = CreateSampleData();
        UpgradeSampleDataMarkers(sampleCategories);
        await StoreAsync(StorageKey, sampleCategories);
        return sampleCategories;
    }

    public async Task SaveCategoriesAsync(IEnumerable<Category> categories)
    {
        await StoreAsync(StorageKey, categories);
        await SetChangedAsync();
    }

    public async Task<List<Debt>> GetDebtsAsync()
    {
        var storedData = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", DebtsStorageKey);
        return storedData is null
            ? []
            : JsonSerializer.Deserialize<List<Debt>>(storedData, JsonOptions)
                ?? throw new InvalidDataException("Upkeep debts in local storage could not be read.");
    }

    public async Task SaveDebtsAsync(IEnumerable<Debt> debts)
    {
        await StoreAsync(DebtsStorageKey, debts);
        await SetChangedAsync();
    }

    public async Task<List<StoredPhoto>> GetPhotosAsync(IEnumerable<Guid> ids) =>
        await jsRuntime.InvokeAsync<List<StoredPhoto>>("upkeep.photos.load", ids);

    public async Task SavePhotosAsync(IEnumerable<StoredPhoto> photos) =>
        await jsRuntime.InvokeVoidAsync("upkeep.photos.save", photos);

    public async Task DeletePhotosAsync(IEnumerable<Guid> ids) =>
        await jsRuntime.InvokeVoidAsync("upkeep.photos.remove", ids);

    public async Task<BackupStatus> GetBackupStatusAsync()
    {
        if (backupStatus is null)
        {
            var storedData = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", BackupStorageKey);
            try
            {
                backupStatus = storedData is null ? null : JsonSerializer.Deserialize<BackupStatus>(storedData, JsonOptions);
            }
            catch (JsonException)
            {
                // Only a reminder depends on it, so it must not stop the app.
            }
            backupStatus ??= new BackupStatus();
        }

        return backupStatus;
    }

    public async Task SaveBackupStatusAsync()
    {
        try
        {
            await StoreAsync(BackupStorageKey, await GetBackupStatusAsync());
        }
        catch (JSException)
        {
        }
    }

    private async Task SetChangedAsync()
    {
        try
        {
            await jsRuntime.InvokeVoidAsync("upkeep.keepData");
        }
        catch (JSException)
        {
            // The data is already saved.
        }

        var status = await GetBackupStatusAsync();
        if (status.ChangedOn is null)
        {
            status.ChangedOn = DateOnly.FromDateTime(DateTime.Today);
            await SaveBackupStatusAsync();
        }
    }

    private async Task StoreAsync<T>(string key, T data) =>
        await jsRuntime.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(data, JsonOptions));

    private static List<Category> CreateSampleData() =>
    [
        new Category
        {
            Name = "Bilar",
            Icon = "car-front",
            IsSampleData = true,
            SubCategories =
            [
                new SubCategory
                {
                    Name = "Volvo V70",
                    AssetType = AssetType.Vehicle,
                    IsSampleData = true,
                    LogEntries =
                    [
                        new LogEntry
                        {
                            Date = new DateOnly(2025, 5, 19),
                            Title = "Oljebyte",
                            Notes = "Motorolja och filter bytta.",
                            Brand = "Castrol",
                            Specifications = "0W-30",
                            Mileage = 80000,
                            IsSampleData = true
                        },
                        new LogEntry
                        {
                            Title = "Byta bromsskivor",
                            IsTask = true,
                            IsSampleData = true,
                            Notes = "Bromsskivorna behöver bytas fram.",
                            Instructions =
                            [
                                new LogInstruction { Text = "Köp bromsskivor" },
                                new LogInstruction { Text = "Byt bromsskivor" }
                            ]
                        }
                    ]
                }
            ]
        },
        new Category
        {
            Name = "Huset",
            Icon = "house",
            IsSampleData = true,
            SubCategories =
            [
                new SubCategory
                {
                    Name = "Villan",
                    AssetType = AssetType.Property,
                    IsSampleData = true,
                    LogEntries =
                    [
                        new LogEntry
                        {
                            Date = new DateOnly(2024, 3, 18),
                            Title = "Ny bänkskiva",
                            Notes = "Ek, matt hårdvaxolja.",
                            Brand = "IKEA",
                            Model = "Karlby",
                            IsSampleData = true
                        },
                        new LogEntry
                        {
                            Date = new DateOnly(2023, 8, 2),
                            Title = "Besiktning av yttertak",
                            Notes = "Taket är i gott skick. Följ upp efter nästa vinter.",
                            Specifications = "Betongpannor",
                            IsSampleData = true
                        },
                        new LogEntry
                        {
                            Title = "Byta filter i pannrummet",
                            IsTask = true,
                            IsSampleData = true,
                            Instructions =
                            [
                                new LogInstruction { Text = "Stäng av värmepumpen" },
                                new LogInstruction { Text = "Byt filtret och starta pumpen igen" }
                            ]
                        }
                    ]
                }
            ]
        },
        new Category
        {
            Name = "Familjen",
            Icon = "users",
            IsSampleData = true,
            SubCategories =
            [
                new SubCategory
                {
                    Name = "Allmänt",
                    IsGeneral = true,
                    IsSampleData = true,
                    LogEntries =
                    [
                        new LogEntry
                        {
                            Title = "Boka tandläkare",
                            IsTask = true,
                            IsSampleData = true
                        }
                    ]
                }
            ]
        }
    ];

    private static bool UpgradeSampleDataMarkers(IEnumerable<Category> categories)
    {
        var changed = false;
        var categoryList = categories.ToList();
        foreach (var category in categoryList.Where(category => category.IsSampleData))
        {
            foreach (var subCategory in category.SubCategories.Where(subCategory => subCategory.IsSampleData is null))
            {
                subCategory.IsSampleData = true;
                changed = true;
            }
            foreach (var logEntry in category.SubCategories.SelectMany(subCategory => subCategory.LogEntries)
                .Where(logEntry => logEntry.IsSampleData is null))
            {
                logEntry.IsSampleData = true;
                changed = true;
            }

            if (category.Name.Equals("Bilen", StringComparison.OrdinalIgnoreCase))
            {
                if (!categoryList.Any(otherCategory =>
                    otherCategory != category &&
                    otherCategory.Name.Equals("Bilar", StringComparison.OrdinalIgnoreCase)))
                {
                    category.Name = "Bilar";
                    changed = true;
                }
            }

            if (category.Name.Equals("Bilar", StringComparison.OrdinalIgnoreCase) ||
                category.Name.Equals("Bilen", StringComparison.OrdinalIgnoreCase))
            {
                var asset = MoveSampleEntriesToAsset(category, "Volvo V70", AssetType.Vehicle, ref changed);
                EnsureSampleTask(asset, "Byta bromsskivor", "Bromsskivorna behöver bytas fram.",
                    ["Köp bromsskivor", "Byt bromsskivor"], ref changed);
            }
            else if (category.Name.Equals("Huset", StringComparison.OrdinalIgnoreCase) ||
                     category.Name.Equals("Hemmet", StringComparison.OrdinalIgnoreCase))
            {
                var asset = MoveSampleEntriesToAsset(category, "Villan", AssetType.Property, ref changed);
                EnsureSampleTask(asset, "Byta filter i pannrummet", string.Empty,
                    ["Stäng av värmepumpen", "Byt filtret och starta pumpen igen"], ref changed);
            }
        }

        return changed;
    }

    private static SubCategory MoveSampleEntriesToAsset(
        Category category,
        string assetName,
        AssetType assetType,
        ref bool changed)
    {
        var subCategory = category.SubCategories.FirstOrDefault(subCategory =>
            subCategory.Name.Equals(assetName, StringComparison.OrdinalIgnoreCase));
        if (subCategory is null)
        {
            subCategory = new SubCategory { Name = assetName, IsSampleData = true };
            category.SubCategories.Add(subCategory);
            changed = true;
        }

        if (subCategory.AssetType != assetType)
        {
            subCategory.AssetType = assetType;
            changed = true;
        }

        foreach (var source in category.SubCategories
            .Where(source => source != subCategory && source.IsSampleData == true)
            .ToList())
        {
            foreach (var entry in source.LogEntries.Where(entry => entry.IsSampleData == true).ToList())
            {
                if (!subCategory.LogEntries.Any(existingEntry => existingEntry.Id == entry.Id))
                {
                    source.LogEntries.Remove(entry);
                    subCategory.LogEntries.Add(entry);
                    changed = true;
                }
            }

            if (source.LogEntries.Count == 0 && source.Lines.Count == 0)
            {
                category.SubCategories.Remove(source);
                changed = true;
            }
        }

        return subCategory;
    }

    private static void EnsureSampleTask(
        SubCategory asset,
        string title,
        string notes,
        string[] instructions,
        ref bool changed)
    {
        if (asset.LogEntries.Any(entry => entry.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        asset.LogEntries.Add(new LogEntry
        {
            Title = title,
            Notes = notes,
            IsTask = true,
            IsSampleData = true,
            Instructions = instructions.Select(text => new LogInstruction { Text = text }).ToList()
        });
        changed = true;
    }
}
