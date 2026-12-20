namespace Upkeep.Models;

public sealed class SubCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public AssetType AssetType { get; set; } = AssetType.Other;

    public string? GroupName { get; set; }

    public bool? IsSampleData { get; set; }

    public List<AssetDetail> Details { get; set; } = [];

    public List<LogEntry> LogEntries { get; set; } = [];
}
