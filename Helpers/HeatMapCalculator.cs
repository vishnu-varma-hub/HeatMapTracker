using HeatMapTracker.Models;

namespace HeatMapTracker.Helpers;

/// <summary>
/// One cell of the heat map grid: its centre and how "hot" it is (0..1).
/// </summary>
public readonly record struct HeatPoint(double Latitude, double Longitude, int Count, double Intensity);

/// <summary>
/// Pure, platform-independent logic that turns raw GPS points into heat map cells.
/// Points are grouped into a square grid; the more visits a cell has, the hotter it is.
/// </summary>
public static class HeatMapCalculator
{
    /// <summary>
    /// Groups points into grid cells.
    /// </summary>
    /// <param name="records">Saved locations.</param>
    /// <param name="cellSizeDegrees">Grid size in degrees (0.0005° ≈ 55 m at the equator).</param>
    public static IReadOnlyList<HeatPoint> BuildGrid(IEnumerable<LocationRecord> records, double cellSizeDegrees = 0.0005)
    {
        ArgumentNullException.ThrowIfNull(records);
        if (cellSizeDegrees <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cellSizeDegrees), "Cell size must be positive.");
        }

        // Key = (row, column) index of the cell; value = number of points inside it.
        var cells = records
            .GroupBy(r => (Row: (long)Math.Floor(r.Latitude / cellSizeDegrees),
                           Col: (long)Math.Floor(r.Longitude / cellSizeDegrees)))
            .Select(g => (g.Key, Count: g.Count()))
            .ToList();

        if (cells.Count == 0)
        {
            return Array.Empty<HeatPoint>();
        }

        int maxCount = cells.Max(c => c.Count);

        return cells
            .Select(c => new HeatPoint(
                Latitude: (c.Key.Row + 0.5) * cellSizeDegrees,   // centre of the cell
                Longitude: (c.Key.Col + 0.5) * cellSizeDegrees,
                Count: c.Count,
                // Log scale so one very busy spot (e.g. home) does not wash out everything else.
                Intensity: Math.Log(1 + c.Count) / Math.Log(1 + maxCount)))
            .ToList();
    }

    /// <summary>
    /// Maps an intensity (0..1) to a colour on the classic heat gradient:
    /// blue → cyan → green → yellow → red.
    /// </summary>
    public static Color GetHeatColor(double intensity, float alpha = 0.55f)
    {
        double t = Math.Clamp(intensity, 0, 1);

        // Gradient stops (position, colour).
        (double Pos, Color Col)[] stops =
        [
            (0.00, Colors.Blue),
            (0.25, Colors.Cyan),
            (0.50, Colors.Lime),
            (0.75, Colors.Yellow),
            (1.00, Colors.Red)
        ];

        for (int i = 1; i < stops.Length; i++)
        {
            if (t <= stops[i].Pos)
            {
                var (p0, c0) = stops[i - 1];
                var (p1, c1) = stops[i];
                float f = (float)((t - p0) / (p1 - p0));

                return new Color(
                    c0.Red + (c1.Red - c0.Red) * f,
                    c0.Green + (c1.Green - c0.Green) * f,
                    c0.Blue + (c1.Blue - c0.Blue) * f,
                    alpha);
            }
        }

        return Colors.Red.WithAlpha(alpha);
    }
}
