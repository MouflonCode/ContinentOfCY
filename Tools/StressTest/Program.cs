using StressTest;

var options = StressOptions.FromEnv();
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cts.Cancel();
};

if (options.Watch)
{
    await new StressWatch(options).RunAsync(cts.Token);
    return;
}

var ramp = new StressRamp(options);
var healthy = await ramp.RunAsync(cts.Token);
var reportPath = ReportPath();

Console.WriteLine();
Console.WriteLine($"Healthy concurrent bots on a 1 GB Game Server: {healthy}");
foreach (var step in ramp.Steps)
{
    Console.WriteLine(
        $"  {step.Bots}: {(step.Healthy ? "ok" : "lag")} {step.Detail} p95={step.P95Ms:0.00}ms max={step.MaxMs:0.00}ms mem={step.MemoryMb:0.0}MiB dockerMem={step.DockerMemoryMb:0.0}MiB cpu={step.CpuPercent:0.00}%");
}

StressReport.Write(reportPath, healthy, ramp);
Console.WriteLine($"Wrote {reportPath}");

static string ReportPath()
{
    var configured = Environment.GetEnvironmentVariable("STRESS_REPORT");
    if (!string.IsNullOrWhiteSpace(configured))
    {
        return configured;
    }

    return Path.Combine("docs", "reports", "packed-crowd-stress.md");
}
