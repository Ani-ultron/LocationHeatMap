using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
// Avoid a name clash with Microsoft.Maui.ApplicationModel.Map
using Map = Microsoft.Maui.Controls.Maps.Map;

namespace LocationHeatMap.Helpers;

/// <summary>
/// Extends the MAUI Map control with heat map drawing.
/// This is the only class that turns heat data into map elements.
/// </summary>
public static class HeatMapRenderer
{
    private const double MinRadiusMeters = 15;
    private const double MaxRadiusMeters = 40;

    public static void RenderHeatMap(this Map map, IReadOnlyList<HeatCell> cells)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(cells);

        map.MapElements.Clear();

        // Draw cool cells first so hot spots end up on top.
        foreach (var cell in cells.OrderBy(c => c.Intensity))
        {
            var color = HeatColorScale.FromIntensity(cell.Intensity);

            map.MapElements.Add(new Circle
            {
                Center = new Location(cell.Latitude, cell.Longitude),
                // Hotter cells are drawn slightly bigger for emphasis.
                Radius = Distance.FromMeters(
                    MinRadiusMeters + (MaxRadiusMeters - MinRadiusMeters) * cell.Intensity),
                FillColor = color,
                StrokeColor = color,
                StrokeWidth = 1
            });
        }
    }
}