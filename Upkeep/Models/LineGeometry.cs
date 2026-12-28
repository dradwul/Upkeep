namespace Upkeep.Models;

/// <summary>A place in meters from A: x towards B, and y to the front.</summary>
public readonly record struct LinePosition(double X, double Y)
{
    public double DistanceTo(LinePosition other) => Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));
}

/// <summary>How well the measurements of a point fit together.</summary>
public enum LineFit
{
    Good,
    Incomplete,

    /// <summary>The two distances cannot reach the same place.</summary>
    Impossible,

    /// <summary>The point should be on the line through A and B, but its distances say otherwise.</summary>
    NotOnLine,

    /// <summary>A few centimeters on the tape move the point more than 30 centimeters.</summary>
    Uncertain
}

public readonly record struct LinePlacement(LineFit Fit, LinePosition? Position = null, double Uncertainty = 0);

/// <summary>Works out where the points of a line are from their distances to A and B.</summary>
public static class LineGeometry
{
    private const double Tolerance = 0.15;
    private const double TapeError = 0.05;
    private const double MaxUncertainty = 0.3;

    public static LinePlacement Place(decimal? baseline, LinePoint point)
    {
        if (baseline is not > 0 || point.DistanceA is not >= 0 || point.DistanceB is not >= 0)
        {
            return new(LineFit.Incomplete);
        }

        var (d, a, b) = ((double)baseline, (double)point.DistanceA, (double)point.DistanceB);
        var gap = Math.Max(d - (a + b), Math.Abs(a - b) - d);
        if (gap > Tolerance)
        {
            return new(LineFit.Impossible);
        }

        var x = (a * a - b * b + d * d) / (2 * d);
        if (point.Side == LineSide.OnLine)
        {
            return new(gap < -Tolerance ? LineFit.NotOnLine : LineFit.Good, new(x, 0));
        }

        var y = Math.Sqrt(Math.Max(0, a * a - x * x));
        var perY = Math.Max(y, 0.01);
        var uncertainty = TapeError * Math.Sqrt(
            Math.Pow(a / d, 2) + Math.Pow(b / d, 2) +
            Math.Pow(a * (1 - x / d) / perY, 2) + Math.Pow(x * b / d / perY, 2));
        return new(uncertainty > MaxUncertainty ? LineFit.Uncertain : LineFit.Good,
            new(x, point.Side == LineSide.Behind ? -y : y), uncertainty);
    }

    /// <summary>The length along the points in meters, or null when a point is not placed.</summary>
    public static double? Length(BuriedLine line)
    {
        var positions = line.Points.Select(point => Place(line.Baseline, point).Position).ToList();
        return positions.Count < 2 || positions.Any(position => position is null)
            ? null
            : positions.Zip(positions.Skip(1), (from, to) => from!.Value.DistanceTo(to!.Value)).Sum();
    }
}
