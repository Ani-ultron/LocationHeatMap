namespace LocationHeatMap.Helpers;

/// <summary>
/// One grid square of the heat map.
/// Intensity is 0..1, relative to the busiest cell.
/// </summary>
public sealed record HeatCell(double Latitude, double Longitude, int Count, double Intensity);