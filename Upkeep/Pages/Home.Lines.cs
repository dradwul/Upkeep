using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Stil.Blazor;
using Stil.Blazor.Components;
using Upkeep.Components;
using Upkeep.Models;

namespace Upkeep.Pages;

/// <summary>Cables and pipes in the ground around a home.</summary>
public partial class Home
{
    private const int MaxLinesPerAsset = 50;
    private SubCategory? lineAsset;
    private BuriedLine? editedLine;

    /// <summary>The line that is being changed, or the asset that gets a new one.</summary>
    [SupplyParameterFromQuery(Name = "ledning")]
    private Guid? LineId { get; set; }

    private static bool CanHaveLines(SubCategory asset) => asset.Lines.Count > 0 || asset is { IsGeneral: false, AssetType: AssetType.Property };

    private void SelectLine()
    {
        lineAsset = LineId is null ? null : selectedCategory?.Assets.FirstOrDefault(asset =>
            asset.Id == LineId || asset.Lines.Any(line => line.Id == LineId));
        editedLine = lineAsset?.Lines.FirstOrDefault(line => line.Id == LineId);
    }

    /// <summary>Opens the form for a line, or for a new one. It is part of the address, so the browser's back button works.</summary>
    private void OpenLine(SubCategory asset, BuriedLine? line)
    {
        scrollToTop = true;
        Navigation.NavigateTo(Navigation.GetUriWithQueryParameter("ledning", line?.Id ?? asset.Id));
    }

    private void CloseLine() => Navigation.NavigateTo(Navigation.GetUriWithQueryParameter("ledning", (Guid?)null), replace: true);

    private async Task<string?> SaveLine(SubCategory asset, BuriedLine line, List<StoredPhoto> added)
    {
        var previous = asset.Lines.FirstOrDefault(item => item.Id == line.Id);
        if (previous is null && asset.Lines.Count >= MaxLinesPerAsset)
        {
            return $"En tillgång kan ha högst {MaxLinesPerAsset} ledningar.";
        }

        var otherLength = categories.SelectMany(GetLines).Where(item => item.Id != line.Id).Sum(GetPhotoLength);
        if (otherLength + GetPhotoLength(line) > StoredPhoto.MaxTotalLength)
        {
            return "Fotona på ledningarna tar för mycket plats tillsammans. Ta bort något foto och försök igen.";
        }

        try
        {
            await LogService.SavePhotosAsync(added);
        }
        catch (JSException)
        {
            return "Fotona kunde inte sparas. Kontrollera lagringsutrymmet och försök igen.";
        }

        var category = selectedCategory!;
        var (lines, wasSampleAsset, wasSampleCategory) = (asset.Lines, asset.IsSampleData, category.IsSampleData);
        asset.Lines = previous is null
            ? [.. lines, line]
            : lines.Select(item => item.Id == line.Id ? line : item).ToList();
        asset.IsSampleData = false;
        ClearSampleCategoryMarkerIfNeeded(category);
        try
        {
            await LogService.SaveCategoriesAsync(categories);
        }
        catch (JSException)
        {
            (asset.Lines, asset.IsSampleData, category.IsSampleData) = (lines, wasSampleAsset, wasSampleCategory);
            await DeletePhotos(added.Select(photo => photo.Id));
            return "Ledningen kunde inte sparas. Kontrollera lagringsutrymmet och försök igen.";
        }

        await DeletePhotos((previous?.Photos ?? []).Select(photo => photo.Id).Except(line.Photos.Select(photo => photo.Id)));
        return null;
    }

    private async Task DeleteLine(SubCategory asset, BuriedLine line)
    {
        var photos = line.Photos.Count == 0 ? "" : " Fotona på den försvinner också.";
        var confirmed = await Dialogs.ConfirmAsync("Ta bort ledningen?", $"{line.Name} går inte att få tillbaka.{photos}",
            new StilConfirmOptions { ConfirmText = "Ta bort", CancelText = "Avbryt", ConfirmVariant = StilVariant.Danger });
        if (!confirmed)
        {
            return;
        }

        var lines = asset.Lines;
        asset.Lines = lines.Where(item => item.Id != line.Id).ToList();
        try
        {
            await LogService.SaveCategoriesAsync(categories);
            await DeletePhotos(line.Photos.Select(photo => photo.Id));
        }
        catch (JSException)
        {
            asset.Lines = lines;
            SetBackupMessage("Ledningen kunde inte tas bort. Försök igen.", true);
        }
        StateHasChanged();
    }

    /// <summary>Removes images that nothing uses any more. If it fails they only take up room.</summary>
    private async Task DeletePhotos(IEnumerable<Guid> ids)
    {
        try
        {
            await LogService.DeletePhotosAsync(ids);
        }
        catch (JSException)
        {
        }
    }

    private static IEnumerable<BuriedLine> GetLines(Category category) => category.SubCategories.SelectMany(asset => asset.Lines);

    private static IEnumerable<Guid> GetPhotoIds(IEnumerable<BuriedLine> lines) => lines.SelectMany(line => line.Photos).Select(photo => photo.Id);

    private static long GetPhotoLength(BuriedLine line) => line.Photos.Sum(photo => (long)photo.Length);

    private static string DescribeLines(int count) => count == 1 ? "1 ledning" : $"{count} ledningar";

    private static IEnumerable<string> GetLineTexts(BuriedLine line) =>
        [line.Name, LineText.Type(line.Type), line.Pipe, line.Contents, line.Depth, line.Notes, line.FixedPointA, line.FixedPointB,
            .. line.Points.Select(point => point.Note), .. line.Photos.Select(photo => photo.Caption)];

    /// <summary>
    /// Gives the restored photos ids of their own, so that the ones stored now are untouched until everything is restored.
    /// </summary>
    private static List<StoredPhoto> PrepareRestoredPhotos(LogBackup backup)
    {
        var contents = (backup.LinePhotos ?? []).ToDictionary(photo => photo.Id);
        var restored = new List<StoredPhoto>();
        foreach (var photo in backup.Categories.SelectMany(GetLines).SelectMany(line => line.Photos))
        {
            if (contents.TryGetValue(photo.Id, out var content))
            {
                photo.Id = Guid.NewGuid();
                photo.Length = content.Length;
                restored.Add(new StoredPhoto { Id = photo.Id, DataUrl = content.DataUrl, Marks = content.Marks });
            }
        }
        return restored;
    }

    private static void ValidateLines(LogBackup backup)
    {
        var lineIds = new HashSet<Guid>();
        var photoIds = new HashSet<Guid>();
        foreach (var asset in backup.Categories.SelectMany(category => category.SubCategories))
        {
            if (asset.Lines is null || asset.Lines.Count > MaxLinesPerAsset || (asset.IsGeneral && asset.Lines.Count > 0) ||
                asset.Lines.Any(line => line is null || !lineIds.Add(line.Id) || !IsValidLine(line, photoIds)))
            {
                throw new InvalidDataException($"Tillgången ”{asset.Name}” innehåller en ogiltig ledning.");
            }
        }

        var contentIds = new HashSet<Guid>();
        long totalLength = 0;
        foreach (var photo in backup.LinePhotos ?? [])
        {
            if (photo is null || !contentIds.Add(photo.Id) || !IsJpegDataUrl(photo.DataUrl) ||
                photo.DataUrl.Length > StoredPhoto.MaxImageLength || photo.Marks?.Length > StoredPhoto.MaxMarksLength ||
                (photo.Marks is not null && MarkedPhoto.Read(photo.Marks) is null))
            {
                throw new InvalidDataException("Säkerhetskopian innehåller ett ogiltigt foto på en ledning.");
            }
            totalLength += photo.Length;
        }
        if (totalLength > StoredPhoto.MaxTotalLength)
        {
            throw new InvalidDataException("Säkerhetskopian innehåller för mycket bilddata.");
        }
    }

    private static bool IsValidLine(BuriedLine line, HashSet<Guid> photoIds) =>
        line.Id != Guid.Empty && !string.IsNullOrWhiteSpace(line.Name) && line.Name.Length <= 80 && Enum.IsDefined(line.Type) &&
        line.Pipe is { Length: <= 80 } && line.Contents is { Length: <= 120 } && line.Notes is { Length: <= 1000 } &&
        line.Depth is { Length: <= 80 } && line.LengthMeters is null or (>= 0 and <= 10000) &&
        line.FixedPointA is { Length: <= 80 } && line.FixedPointB is { Length: <= 80 } &&
        line.Baseline is null or (> 0 and <= 500) &&
        line.Points is { Count: <= BuriedLine.MaxPoints } && line.Photos is { Count: <= BuriedLine.MaxPhotos } &&
        line.Points.All(point => point is not null && point.Id != Guid.Empty && Enum.IsDefined(point.Side) &&
            point.DistanceA is null or (>= 0 and <= 500) && point.DistanceB is null or (>= 0 and <= 500) &&
            point.DepthCm is null or (>= 0 and <= 1000) && point.Note is { Length: <= 120 }) &&
        line.Points.Select(point => point.Id).Distinct().Count() == line.Points.Count &&
        line.Photos.All(photo => photo is not null && photo.Id != Guid.Empty && photoIds.Add(photo.Id) &&
            photo.Caption is { Length: <= 120 } && photo.Width is > 0 and <= 10000 && photo.Height is > 0 and <= 10000 && photo.Length >= 0);

    private static bool IsJpegDataUrl(string? dataUrl)
    {
        const string prefix = "data:image/jpeg;base64,";
        if (dataUrl is null || !dataUrl.StartsWith(prefix, StringComparison.Ordinal))
        {
            return false;
        }

        var base64 = dataUrl.AsSpan(prefix.Length);
        return base64.Length > 0 && System.Buffers.Text.Base64.IsValid(base64);
    }
}
