using System.Globalization;
using Upkeep.Models;

namespace Upkeep.Components;

/// <summary>How lines in the ground are written.</summary>
public static class LineText
{
    private static readonly CultureInfo SwedishCulture = CultureInfo.GetCultureInfo("sv-SE");

    public static string Type(LineType type) => type switch
    {
        LineType.Electricity => "El",
        LineType.Water => "Vatten",
        LineType.Sewage => "Avlopp",
        LineType.Data => "Fiber eller data",
        LineType.Drainage => "Dränering",
        LineType.Heating => "Värme",
        _ => "Annat"
    };

    public static string Side(LineSide side) => side switch
    {
        LineSide.Behind => "Bakom",
        LineSide.OnLine => "På linjen",
        _ => "Framför"
    };

    public static string Meters(decimal meters) => meters.ToString("0.##", SwedishCulture) + " m";

    public static string Meters(double meters) => meters.ToString("0.0", SwedishCulture) + " m";

    public static string FixedPoint(string letter, string name) => name.Length == 0 ? letter : $"{letter}, {name}";

    /// <summary>What is wrong with the measurements of a point, or null.</summary>
    public static string? Problem(LinePlacement placement) => placement.Fit switch
    {
        LineFit.Impossible => "Måtten går inte ihop med avståndet mellan A och B. Mät igen.",
        LineFit.NotOnLine => "Måtten säger att punkten inte ligger på linjen genom A och B. Välj framför eller bakom.",
        LineFit.Uncertain => "Läget blir osäkert, eftersom punkten ligger nära linjen genom A och B eller långt bort. Välj På linjen om den ligger där.",
        _ => null
    };

    /// <summary>For example "El · 12,4 m · 4 punkter · 2 foton".</summary>
    public static string Summary(BuriedLine line)
    {
        var parts = new List<string> { Type(line.Type) };
        if (line.LengthMeters is { } known)
        {
            parts.Add(Meters(known));
        }
        else if (LineGeometry.Length(line) is { } length)
        {
            parts.Add(Meters(length));
        }
        if (line.Points.Count > 0)
        {
            parts.Add(line.Points.Count == 1 ? "1 punkt" : $"{line.Points.Count} punkter");
        }
        if (line.Photos.Count > 0)
        {
            parts.Add(line.Photos.Count == 1 ? "1 foto" : $"{line.Photos.Count} foton");
        }
        return string.Join(" · ", parts);
    }
}
