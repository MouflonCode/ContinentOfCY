using System.Globalization;

namespace StressTest;

public static class DockerStats
{
    public static ContainerStats Parse(string text)
    {
        var parts = text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
        {
            return new ContainerStats();
        }

        return new ContainerStats
        {
            CpuPercent = ParseCpu(parts[0]),
            MemoryBytes = ParseSize(parts[1])
        };
    }

    public static ContainerStats Higher(ContainerStats current, ContainerStats next)
    {
        return new ContainerStats
        {
            CpuPercent = Math.Max(current.CpuPercent, next.CpuPercent),
            MemoryBytes = Math.Max(current.MemoryBytes, next.MemoryBytes)
        };
    }

    private static double ParseCpu(string text)
    {
        var trimmed = text.Trim().TrimEnd('%');
        return double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? value
            : 0;
    }

    public static long ParseSize(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.EndsWith("GiB", StringComparison.OrdinalIgnoreCase))
        {
            return (long)(double.Parse(trimmed[..^3], CultureInfo.InvariantCulture) * 1024 * 1024 * 1024);
        }

        if (trimmed.EndsWith("MiB", StringComparison.OrdinalIgnoreCase))
        {
            return (long)(double.Parse(trimmed[..^3], CultureInfo.InvariantCulture) * 1024 * 1024);
        }

        if (trimmed.EndsWith("KiB", StringComparison.OrdinalIgnoreCase))
        {
            return (long)(double.Parse(trimmed[..^3], CultureInfo.InvariantCulture) * 1024);
        }

        return 0;
    }
}

public sealed class ContainerStats
{
    public double CpuPercent { get; init; }
    public long MemoryBytes { get; init; }

    public double MemoryMb => MemoryBytes / (1024d * 1024d);

    public bool HasSample => MemoryBytes > 0 || CpuPercent > 0;
}
