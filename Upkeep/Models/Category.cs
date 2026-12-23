using System.Text.Json.Serialization;

namespace Upkeep.Models;

public sealed class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = "box";

    public bool IsSampleData { get; set; }

    public List<CategoryDetail> Details { get; set; } = [];

    public List<SubCategory> SubCategories { get; set; } = [];

    /// <summary>The assets, without the part that holds the category's own tasks.</summary>
    [JsonIgnore]
    public IEnumerable<SubCategory> Assets => SubCategories.Where(subCategory => !subCategory.IsGeneral);

    /// <summary>The part that holds the category's own tasks, if it has had any.</summary>
    [JsonIgnore]
    public SubCategory? General => SubCategories.FirstOrDefault(subCategory => subCategory.IsGeneral);

    public SubCategory GetOrAddGeneral()
    {
        if (General is { } existing)
        {
            return existing;
        }

        // The name is only seen in the stored data. IsSampleData is set so that the sample-data upgrade leaves it alone.
        var general = new SubCategory { Name = "Allmänt", IsGeneral = true, IsSampleData = false };
        SubCategories.Add(general);
        return general;
    }
}
