namespace ContinentOfCY.Game;

public static class TickMath
{
    public static double Average(List<double> samples)
    {
        if (samples.Count == 0)
        {
            return 0;
        }

        var total = 0d;
        foreach (var sample in samples)
        {
            total += sample;
        }

        return total / samples.Count;
    }

    public static double Max(List<double> samples)
    {
        var max = 0d;
        foreach (var sample in samples)
        {
            if (sample > max)
            {
                max = sample;
            }
        }

        return max;
    }

    public static double Percentile95(List<double> samples)
    {
        if (samples.Count == 0)
        {
            return 0;
        }

        var ordered = samples.ToArray();
        Array.Sort(ordered);
        var index = (int)Math.Ceiling(ordered.Length * 0.95d) - 1;
        return ordered[Math.Clamp(index, 0, ordered.Length - 1)];
    }
}
