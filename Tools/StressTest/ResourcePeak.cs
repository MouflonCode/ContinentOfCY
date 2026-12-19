namespace StressTest;

public sealed class ResourcePeak
{
    public ContainerStats Stats { get; private set; } = new();

    public void Include(ContainerStats stats)
    {
        Stats = DockerStats.Higher(Stats, stats);
    }
}
