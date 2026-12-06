using OriginalCircuit.Eda.Enums;

namespace OriginalCircuit.Eda.Rendering;

/// <summary>
/// The dash pattern each backend strokes a <see cref="LineStyle"/> with.
/// </summary>
public static class LineDashPattern
{
    /// <summary>
    /// The on/off lengths, in pixels, for a stroke of the given width, or <see langword="null"/> for a solid line.
    /// The pattern (dash 8, gap 4, dot 2 for a one-pixel stroke) grows with the stroke, so the round caps of a wide
    /// line do not close its gaps; a stroke one pixel wide or less keeps the one-pixel pattern.
    /// </summary>
    /// <param name="style">The line style.</param>
    /// <param name="strokeWidth">The stroke width in pixels.</param>
    public static double[]? Get(LineStyle style, double strokeWidth)
    {
        double[]? unit = style switch
        {
            LineStyle.Dash => [8, 4],
            LineStyle.Dot => [2, 4],
            LineStyle.DashDot => [8, 4, 2, 4],
            LineStyle.DashDotDot => [8, 4, 2, 4, 2, 4],
            _ => null
        };
        if (unit is null) return null;

        var scale = Math.Max(1.0, strokeWidth);
        for (var i = 0; i < unit.Length; i++)
            unit[i] *= scale;
        return unit;
    }
}
