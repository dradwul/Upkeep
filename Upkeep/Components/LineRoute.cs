using Stil.Blazor;

namespace Upkeep.Components;

/// <summary>A point of a line drawn on a photo, in the drawing's units.</summary>
/// <param name="IsAbove">The way here from the point before is above ground.</param>
public readonly record struct RoutePoint(double X, double Y, bool IsAbove);

/// <summary>
/// The route of a cable or pipe on a photo. It is kept among the photo's other marks as strokes, one for
/// each stretch under or above ground, whose ids tell them from strokes that are drawn by hand.
/// </summary>
public static class LineRoute
{
    private const string UnderPrefix = "under-";
    private const string AbovePrefix = "ovan-";

    public static bool HasUnder(StilDrawing? drawing) => drawing?.Shapes.Any(shape => shape.Id.StartsWith(UnderPrefix, StringComparison.Ordinal)) == true;

    public static bool HasAbove(StilDrawing? drawing) => drawing?.Shapes.Any(shape => shape.Id.StartsWith(AbovePrefix, StringComparison.Ordinal)) == true;

    /// <summary>The drawing with this route instead of the one it had, or null when nothing is left.</summary>
    public static StilDrawing? Replace(StilDrawing? drawing, int width, int height, IReadOnlyList<RoutePoint> route)
    {
        var (w, h) = (drawing?.Width ?? width, drawing?.Height ?? height);
        var size = Math.Max(w, h) / 110;
        var shapes = new List<StilDrawingShape>();
        for (var start = 0; start < route.Count - 1;)
        {
            var isAbove = route[start + 1].IsAbove;
            var end = start + 1;
            while (end + 1 < route.Count && route[end + 1].IsAbove == isAbove)
            {
                end++;
            }

            shapes.Add(new StilDrawingStroke(WithRoundedCorners(route.Skip(start).Take(end - start + 1).ToList(), size * 2))
            {
                Id = $"{(isAbove ? AbovePrefix : UnderPrefix)}{shapes.Count}",
                Color = isAbove ? StilDrawingColor.Info : StilDrawingColor.Danger,
                Size = Math.Round(size, 2)
            });
            start = end;
        }

        shapes.AddRange(drawing?.Shapes.Where(shape => !IsRoute(shape)) ?? []);
        return shapes.Count == 0 ? null : new StilDrawing(w, h, shapes);
    }

    /// <summary>The points of the route, without the ones that only round its corners.</summary>
    public static List<RoutePoint> Read(StilDrawing? drawing)
    {
        var route = new List<RoutePoint>();
        foreach (var stroke in drawing?.Shapes.OfType<StilDrawingStroke>().Where(IsRoute) ?? [])
        {
            var isAbove = stroke.Id.StartsWith(AbovePrefix, StringComparison.Ordinal);
            var points = Simplify(stroke.Points.Select(point => new RoutePoint(point.X, point.Y, isAbove)).ToList(), 1);
            if (route.Count > 0 && Distance(route[^1], points[0]) < 1)
            {
                points.RemoveAt(0);
            }
            route.AddRange(points);
        }
        return route;
    }

    /// <summary>Leaves out points that are closer than the tolerance to the line between the ones that are kept.</summary>
    public static List<RoutePoint> Simplify(IReadOnlyList<RoutePoint> points, double tolerance)
    {
        if (points.Count < 3)
        {
            return [.. points];
        }

        var keep = new bool[points.Count];
        keep[0] = keep[^1] = true;
        var stretches = new Stack<(int From, int To)>([(0, points.Count - 1)]);
        while (stretches.TryPop(out var stretch))
        {
            var (farthest, distance) = (-1, tolerance);
            for (var i = stretch.From + 1; i < stretch.To; i++)
            {
                if (DistanceToLine(points[i], points[stretch.From], points[stretch.To]) is var candidate && candidate > distance)
                {
                    (farthest, distance) = (i, candidate);
                }
            }
            if (farthest >= 0)
            {
                keep[farthest] = true;
                stretches.Push((stretch.From, farthest));
                stretches.Push((farthest, stretch.To));
            }
        }
        return points.Where((_, i) => keep[i]).ToList();
    }

    private static bool IsRoute(StilDrawingShape shape) =>
        shape.Id.StartsWith(UnderPrefix, StringComparison.Ordinal) || shape.Id.StartsWith(AbovePrefix, StringComparison.Ordinal);

    // A stroke curves between its points, so a point close to each corner keeps the stretches straight.
    private static List<StilDrawingPoint> WithRoundedCorners(IReadOnlyList<RoutePoint> route, double radius)
    {
        var points = new List<StilDrawingPoint> { At(route[0], route[0], 0) };
        for (var i = 1; i < route.Count; i++)
        {
            var share = Math.Min(0.5, radius / Math.Max(1, Distance(route[i - 1], route[i])));
            points.Add(At(route[i - 1], route[i], share));
            points.Add(At(route[i - 1], route[i], 1 - share));
            points.Add(At(route[i - 1], route[i], 1));
        }
        return points;

        static StilDrawingPoint At(RoutePoint from, RoutePoint to, double share) =>
            new(Math.Round(from.X + (to.X - from.X) * share, 1), Math.Round(from.Y + (to.Y - from.Y) * share, 1));
    }

    public static double Distance(RoutePoint a, RoutePoint b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));

    private static double DistanceToLine(RoutePoint point, RoutePoint from, RoutePoint to)
    {
        var (x, y) = (to.X - from.X, to.Y - from.Y);
        var length = x * x + y * y;
        var share = length == 0 ? 0 : Math.Clamp(((point.X - from.X) * x + (point.Y - from.Y) * y) / length, 0, 1);
        return Distance(point, new(from.X + x * share, from.Y + y * share, false));
    }
}
