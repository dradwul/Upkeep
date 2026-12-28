namespace Upkeep.Models;

public sealed class SubCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public AssetType AssetType { get; set; } = AssetType.Other;

    /// <summary>
    /// Holds the category's own tasks, such as a dentist appointment, instead of being an asset.
    /// A category has at most one, created when it is first needed.
    /// </summary>
    public bool IsGeneral { get; set; }

    public string? GroupName { get; set; }

    public bool? IsSampleData { get; set; }

    public List<AssetDetail> Details { get; set; } = [];

    public List<LogEntry> LogEntries { get; set; } = [];

    /// <summary>Cables and pipes in the ground.</summary>
    public List<BuriedLine> Lines { get; set; } = [];

    /// <summary>The asset's name, or the category's for its own tasks.</summary>
    public string NameIn(Category category) => IsGeneral ? category.Name : Name;

    /// <summary>For example "Bilar · Volvo V70", or only the category for its own tasks.</summary>
    public string PathIn(Category category) => IsGeneral ? category.Name : $"{category.Name} · {Name}";
}
