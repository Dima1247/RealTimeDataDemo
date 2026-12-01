namespace RealTimeDataDemo.Core.Models;

public sealed record ServerInfoModel
{
    public string Name { get; set; }
    public bool NativeAot { get; set; }
    public string Runtime { get; set; }
    public double StartupMs { get; set; }
    public double MemoryMb { get; set; }
    public int ThreadCount { get; set; }
    public int Connections { get; set; }
    public double CpuPercent { get; set; }
}
