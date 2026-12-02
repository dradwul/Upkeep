namespace Upkeep.Models;

public sealed class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = "box";

    public bool IsSampleData { get; set; }

    public List<CategoryDetail> Details { get; set; } = [];

    public List<SubCategory> SubCategories { get; set; } = [];
}
