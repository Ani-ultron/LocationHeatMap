using LocationHeatMap.Models;

namespace LocationHeatMap.Helpers;

/// <summary>
/// Aggregates GPS points into fixed grid cells (pure logic: no UI, easy to unit test).
/// Gaps between consecutive readings are filled in, so every pass along a path
/// marks every cell it crosses, regardless of travel speed.
/// </summary>
public static class HeatMapBuilder
{
    /// <summary>About 17 m per cell: small enough that dots stay close to the road.</summary>
    public const double DefaultCellSizeDegrees = 0.00015;

    /// <summary>
    /// Count at which a cell is fully "hot" (red outline): about 6 passes,
    /// or about 30 seconds standing in the same spot (one reading every 5 s).
    /// Also stops a fresh session (every cell = 1) from showing all red.
    /// </summary>
    private const int MinCountForMaxHeat = 6;

    /// <summary>Readings further apart in time than this are not connected (separate sessions).</summary>
    private static readonly TimeSpan MaxTimeGapToConnect = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Readings further apart than ~300 m are not connected
    /// (e.g. the emulator route jumping from its end back to its start).
    /// </summary>
    private const double MaxDistanceToConnectDegrees = 0.003;

    public static IReadOnlyList<HeatCell> BuildCells(
        IEnumerable<LocationPoint> points,
        double cellSizeDegrees = DefaultCellSizeDegrees)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (cellSizeDegrees <= 0)
            throw new ArgumentOutOfRangeException(nameof(cellSizeDegrees), "Cell size must be positive.");

        var ordered = points.OrderBy(p => p.TimestampUtc).ToList();

        // Snap every (real + filled-in) sample to a grid square and count per square.
        var groups = Densify(ordered, cellSizeDegrees)
            .GroupBy(s => (
                Row: (long)Math.Floor(s.Latitude / cellSizeDegrees),
                Col: (long)Math.Floor(s.Longitude / cellSizeDegrees)))
            .Select(g => new
            {
                Count = g.Count(),
                // Fixed center of the grid square: dots never move, only their color changes.
                Latitude = (g.Key.Row + 0.5) * cellSizeDegrees,
                Longitude = (g.Key.Col + 0.5) * cellSizeDegrees
            })
            .ToList();

        if (groups.Count == 0)
            return Array.Empty<HeatCell>();

        // Linear intensity relative to the busiest cell, but never below the threshold.
        int maxCount = Math.Max(groups.Max(g => g.Count), MinCountForMaxHeat);

        return groups
            .Select(g => new HeatCell(
                g.Latitude,
                g.Longitude,
                g.Count,
                Math.Min(1.0, (double)g.Count / maxCount)))
            .ToList();
    }

    /// <summary>
    /// Returns every real reading plus evenly spaced in-between samples (about one per cell)
    /// along the straight line to the next reading, when the two belong to the same movement.
    /// </summary>
    private static IEnumerable<(double Latitude, double Longitude)> Densify(
        IReadOnlyList<LocationPoint> ordered, double stepDegrees)
    {
        for (int i = 0; i < ordered.Count; i++)
        {
            var current = ordered[i];
            yield return (current.Latitude, current.Longitude);

            if (i == ordered.Count - 1)
                break;

            var next = ordered[i + 1];

            // Don't connect readings from different sessions...
            if (next.TimestampUtc - current.TimestampUtc > MaxTimeGapToConnect)
                continue;

            double dLat = next.Latitude - current.Latitude;
            double dLon = next.Longitude - current.Longitude;
            double distanceDegrees = Math.Sqrt(dLat * dLat + dLon * dLon);

            // ...or across a "jump" (e.g. route restart).
            if (distanceDegrees > MaxDistanceToConnectDegrees)
                continue;

            // Linear interpolation: one sample roughly every cell along the segment.
            int steps = (int)Math.Floor(distanceDegrees / stepDegrees);
            for (int s = 1; s < steps; s++)
            {
                double t = (double)s / steps;
                yield return (current.Latitude + dLat * t, current.Longitude + dLon * t);
            }
        }
    }
}