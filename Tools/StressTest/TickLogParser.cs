using System.Globalization;

namespace StressTest;

public static class TickLogParser
{
    public static List<TickLine> Parse(string logs)
    {
        var lines = new List<TickLine>();
        foreach (var raw in logs.Split('\n'))
        {
            var line = ParseLine(raw);
            if (line != null)
            {
                lines.Add(line);
            }
        }

        return lines;
    }

    private static TickLine? ParseLine(string raw)
    {
        var start = raw.IndexOf("TICK_STATS ", StringComparison.Ordinal);
        if (start < 0)
        {
            return null;
        }

        var fields = Fields(raw[start..]);
        if (!fields.TryGetValue("ticks", out var ticks))
        {
            return null;
        }

        return new TickLine
        {
            OnlinePlayers = Int(fields, "online"),
            Ticks = int.Parse(ticks, CultureInfo.InvariantCulture),
            LateTicks = Int(fields, "late"),
            AvgMs = Double(fields, "avgMs"),
            MaxMs = Double(fields, "maxMs"),
            P95Ms = Double(fields, "p95Ms"),
            MemoryMb = Double(fields, "memMb"),
            Lagging = Int(fields, "lag") == 1,
            AoiMs = Double(fields, "aoiMs"),
            MoveMs = Double(fields, "moveMs"),
            FlushMs = Double(fields, "flushMs")
        };
    }

    private static Dictionary<string, string> Fields(string line)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var part in line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var split = part.Split('=', 2);
            if (split.Length == 2)
            {
                fields[split[0]] = split[1].Trim();
            }
        }

        return fields;
    }

    private static int Int(Dictionary<string, string> fields, string key)
    {
        return fields.TryGetValue(key, out var value) ? int.Parse(value, CultureInfo.InvariantCulture) : 0;
    }

    private static double Double(Dictionary<string, string> fields, string key)
    {
        return fields.TryGetValue(key, out var value) ? double.Parse(value, CultureInfo.InvariantCulture) : 0;
    }
}
