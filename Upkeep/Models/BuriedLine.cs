using System.Text.Json.Serialization;

namespace Upkeep.Models;

public enum LineType
{
    Electricity = 0,
    Water = 1,
    Sewage = 2,
    Data = 3,
    Drainage = 4,
    Heating = 5,
    Other = 6
}

/// <summary>Where a point is, seen from someone who has A to the left and B to the right.</summary>
public enum LineSide
{
    Front = 0,
    Behind = 1,
    OnLine = 2
}

/// <summary>
/// A cable or a pipe in the ground. Its route is drawn on photos. Points can also be measured from two
/// fixed points, A and B, and are then drawn to scale.
/// </summary>
public sealed class BuriedLine
{
    public const int MaxPoints = 100;
    public const int MaxPhotos = 8;

    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public LineType Type { get; set; }

    /// <summary>The day it was laid.</summary>
    public DateOnly? Date { get; set; }

    /// <summary>What the pipe looks like, for example "gult, 50 mm".</summary>
    public string Pipe { get; set; } = string.Empty;

    /// <summary>What lies in the pipe, for example "EKKJ 5G6".</summary>
    public string Contents { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    /// <summary>Meters, as the user knows it. Measured points give a length of their own.</summary>
    public decimal? LengthMeters { get; set; }

    /// <summary>In words, for example "40 cm, 60 cm under gården".</summary>
    public string Depth { get; set; } = string.Empty;

    /// <summary>What A is, for example a corner of the house.</summary>
    public string FixedPointA { get; set; } = string.Empty;

    public string FixedPointB { get; set; } = string.Empty;

    /// <summary>Meters between A and B.</summary>
    public decimal? Baseline { get; set; }

    /// <summary>In the order that the line runs.</summary>
    public List<LinePoint> Points { get; set; } = [];

    public List<LinePhoto> Photos { get; set; } = [];
}

public sealed class LinePoint
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Meters from A.</summary>
    public decimal? DistanceA { get; set; }

    /// <summary>Meters from B.</summary>
    public decimal? DistanceB { get; set; }

    public LineSide Side { get; set; }

    public int? DepthCm { get; set; }

    public string Note { get; set; } = string.Empty;

    [JsonIgnore]
    public bool IsEmpty => DistanceA is null && DistanceB is null && DepthCm is null && string.IsNullOrWhiteSpace(Note);
}

/// <summary>A photo of a line. The image itself is a <see cref="StoredPhoto"/> with the same id.</summary>
public sealed class LinePhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Caption { get; set; } = string.Empty;

    public int Width { get; set; }

    public int Height { get; set; }

    /// <summary>How many characters the image and its marks take in storage and in a backup.</summary>
    public int Length { get; set; }
}

/// <summary>
/// An image and the marks drawn on it. It is kept in IndexedDB, which has room for photos, and is
/// never changed: a photo with new marks gets a new id, so that a save that fails leaves the old one.
/// </summary>
public sealed class StoredPhoto
{
    public const int MaxImageLength = 1536 * 1024;
    public const int MaxMarksLength = 512 * 1024;
    public const int MaxTotalLength = 40 * 1024 * 1024;

    public Guid Id { get; set; }

    public string DataUrl { get; set; } = string.Empty;

    /// <summary>A StilDrawing as JSON, or null without marks.</summary>
    public string? Marks { get; set; }

    [JsonIgnore]
    public int Length => DataUrl.Length + (Marks?.Length ?? 0);
}
