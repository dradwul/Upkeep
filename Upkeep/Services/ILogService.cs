using Upkeep.Models;

namespace Upkeep.Services;

public interface ILogService
{
    Task<IReadOnlyList<Category>> GetCategoriesAsync();

    Task SaveCategoriesAsync(IEnumerable<Category> categories);

    Task<List<Debt>> GetDebtsAsync();

    Task SaveDebtsAsync(IEnumerable<Debt> debts);

    /// <summary>The photos that are stored here. One that is missing is left out.</summary>
    Task<List<StoredPhoto>> GetPhotosAsync(IEnumerable<Guid> ids);

    /// <summary>Stores all of the photos, or none if it fails.</summary>
    Task SavePhotosAsync(IEnumerable<StoredPhoto> photos);

    Task DeletePhotosAsync(IEnumerable<Guid> ids);
}
