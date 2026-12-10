using LocationHeatMap.Models;

namespace LocationHeatMap.Helpers;

/// <summary>
/// Aggregates raw GPS points into grid cells (pure logic: no UI, easy to unit test).
/// </summary>
public static class HeatMapBuilder
{
    /// <summary>About 33 m of latitude per cell. Smaller = more detail, more circles.</summary>
    public const double DefaultCellSizeDegrees = 0.0003;

    public static IReadOnlyList<HeatCell> BuildCells(
        IEnumerable<LocationPoint> points,
        double cellSizeDegrees = DefaultCellSizeDegrees)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (cellSizeDegrees <= 0)
            throw new ArgumentOutOfRangeException(nameof(cellSizeDegrees), "Cell size must be positive.");

        // Snap each point to a grid square, then group points that share a square.
        var groups = points
            .GroupBy(p => (
                Row: (long)Math.Floor(p.Latitude / cellSizeDegrees),
                Col: (long)Math.Floor(p.Longitude / cellSizeDegrees)))
            .Select(g => new
            {
                Count = g.Count(),
                // Average position (not the square's corner) so circles follow the actual path.
                Latitude = g.Average(p => p.Latitude),
                Longitude = g.Average(p => p.Longitude)
            })
            .ToList();

        if (groups.Count == 0)
            return Array.Empty<HeatCell>();

        int maxCount = groups.Max(g => g.Count);

        // Logarithmic scaling: one extremely busy cell (e.g. where you stood still
        // for an hour) shouldn't make every other cell look cold.
        // log(1 + count) grows quickly for small counts and slowly for large ones.
        double maxLog = Math.Log(1 + maxCount);

        return groups
            .Select(g => new HeatCell(
                g.Latitude,
                g.Longitude,
                g.Count,
                Math.Log(1 + g.Count) / maxLog))
            .ToList();
    }
}