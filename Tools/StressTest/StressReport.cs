using System.Globalization;
using System.Text;

namespace StressTest;

public static class StressReport
{
    public static void Write(string path, int healthy, StressRamp ramp)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(path, Build(healthy, ramp));
    }

    private static string Build(int healthy, StressRamp ramp)
    {
        var text = new StringBuilder();
        text.AppendLine("# Packed Crowd Stress Report");
        text.AppendLine();
        text.AppendLine($"Generated: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}");
        text.AppendLine($"Healthy concurrent bots on a 1 GB Game Server: {healthy}");
        text.AppendLine();
        text.AppendLine("Playable means the Game Server stayed up, stayed under 90% of the 1 GB cap, kept every expected bot online, and held tick p95 at or under 50 ms.");
        text.AppendLine();
        AppendSteps(text, ramp.Steps);
        AppendProblems(text, ramp.Problems);
        return text.ToString();
    }

    private static void AppendSteps(StringBuilder text, IReadOnlyList<StepResult> steps)
    {
        text.AppendLine("## Steps");
        text.AppendLine();
        text.AppendLine("| Bots | Result | Detail | p95 ms | max ms | Working set MiB | Docker MiB | CPU % |");
        text.AppendLine("| ---: | --- | --- | ---: | ---: | ---: | ---: | ---: |");
        foreach (var step in steps)
        {
            text.AppendLine(
                $"| {step.Bots} | {step.Status} | {step.Detail} | {step.P95Ms:0.00} | {step.MaxMs:0.00} | {step.MemoryMb:0.0} | {step.DockerMemoryMb:0.0} | {step.CpuPercent:0.00} |");
        }

        text.AppendLine();
    }

    private static void AppendProblems(StringBuilder text, IReadOnlyList<string> problems)
    {
        text.AppendLine("## Problems");
        text.AppendLine();
        if (problems.Count == 0)
        {
            text.AppendLine("No join, crash, memory, or tick-lag failures were recorded.");
            return;
        }

        foreach (var problem in problems)
        {
            text.AppendLine("```");
            text.AppendLine(problem);
            text.AppendLine("```");
            text.AppendLine();
        }
    }
}

public sealed class StepResult
{
    public int Bots { get; init; }
    public bool Healthy { get; init; }
    public string Detail { get; init; } = string.Empty;
    public double MaxMs { get; init; }
    public double P95Ms { get; init; }
    public double MemoryMb { get; init; }
    public double CpuPercent { get; init; }
    public double DockerMemoryMb { get; init; }

    public string Status => Healthy ? "ok" : "fail";
}
