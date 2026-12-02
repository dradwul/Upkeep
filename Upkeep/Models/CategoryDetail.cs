namespace Upkeep.Models;

public sealed class CategoryDetail
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Label { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
}
