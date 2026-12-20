namespace Upkeep.Models;

public sealed class AssetDetail
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public AssetDetailType Type { get; set; }

    public string Value { get; set; } = string.Empty;
}
