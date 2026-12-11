using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
// Avoid a name clash with Microsoft.Maui.ApplicationModel.Map
using Map = Microsoft.Maui.Controls.Maps.Map;

namespace LocationHeatMap.Helpers;

/// <summary>
/// Extends the MAUI Map control with heat map drawing.
/// Style: every cell has the same blue fill; the outline color shows the heat
/// (blue = visited briefly, red = visited a lot). Overlapping hot cells form a
/// red band with blue showing through, matching the reference design.
/// </summary>
public static class HeatMapRenderer
{
    // Uniform dot size, like the reference screenshots.
    private const double DotRadiusMeters = 10;

    // Outline thickness in pixels; thick enough for the heat color to stand out.
    private const float OutlineWidth = 4f;

    // Base fill shared by every dot.
    private static readonly Color FillColor = Colors.Blue.WithAlpha(0.7f);

    public static void RenderHeatMap(this Map map, IReadOnlyList<HeatCell> cells)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(cells);

        map.MapElements.Clear();

        // Draw cool cells first so hot (red-outlined) cells end up on top.
        foreach (var cell in cells.OrderBy(c => c.Intensity))
        {
            map.MapElements.Add(new Circle
            {
                Center = new Location(cell.Latitude, cell.Longitude),
                Radius = Distance.FromMeters(DotRadiusMeters),
                FillColor = FillColor,
                // Fully opaque outline so the heat color reads clearly.
                StrokeColor = HeatColorScale.FromIntensity(cell.Intensity, alpha: 1f),
                StrokeWidth = OutlineWidth
            });
        }
    }
}