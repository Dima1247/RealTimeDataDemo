namespace RealTimeDataDemo.Core.Models;

public sealed record ServerInfoModel
{
    public string? Name { get; init; }
    public bool NativeAot { get; init; }
    public string? Runtime { get; init; }
    public double StartupMs { get; init; }
    public double MemoryMb { get; init; }
    public int ThreadCount { get; init; }
    public int Connections { get; init; }
    public double CpuPercent { get; init; }
}
