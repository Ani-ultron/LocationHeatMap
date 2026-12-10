namespace LocationHeatMap.Helpers;

/// <summary>Maps an intensity (0..1) to a blue → cyan → green → yellow → red gradient.</summary>
public static class HeatColorScale
{
    private static readonly Color[] Stops =
        { Colors.Blue, Colors.Cyan, Colors.Lime, Colors.Yellow, Colors.Red };

    public static Color FromIntensity(double intensity, float alpha = 0.6f)
    {
        intensity = Math.Clamp(intensity, 0, 1);

        // Find which two color stops the intensity falls between...
        double scaled = intensity * (Stops.Length - 1);
        int index = (int)Math.Floor(scaled);
        if (index >= Stops.Length - 1)
            return Stops[^1].WithAlpha(alpha);

        // ...and blend between them (linear interpolation).
        double t = scaled - index;
        Color from = Stops[index];
        Color to = Stops[index + 1];

        return new Color(
            (float)(from.Red + (to.Red - from.Red) * t),
            (float)(from.Green + (to.Green - from.Green) * t),
            (float)(from.Blue + (to.Blue - from.Blue) * t),
            alpha);
    }
}