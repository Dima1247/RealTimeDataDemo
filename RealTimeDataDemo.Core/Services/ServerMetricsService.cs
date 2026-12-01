using System.Diagnostics;
using System.Runtime.CompilerServices;
using RealTimeDataDemo.Core.Models;

namespace RealTimeDataDemo.Core.Services;

public sealed class ServerMetricsService
{
    private readonly Lock _lock = new();
    private int _connections;
    private TimeSpan _lastCpu = Process.GetCurrentProcess().TotalProcessorTime;
    private long _lastTicks = Stopwatch.GetTimestamp();

    public int Connections => Volatile.Read(ref _connections);

    public void ConnectionOpened() => Interlocked.Increment(ref _connections);

    public void ConnectionClosed() => Interlocked.Decrement(ref _connections);

    public ServerInfoModel GetServerInfo(
        string name,
        double startupMs)
    {
        using var process = Process.GetCurrentProcess();
        return new ServerInfoModel
        {
            Name = name,
            NativeAot = RuntimeFeature.IsDynamicCodeSupported,
            Runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            StartupMs = Math.Round(startupMs),
            MemoryMb = Math.Round(process.WorkingSet64 / 1024d / 1024d, 1),
            ThreadCount = process.Threads.Count,
            Connections = Connections,
            CpuPercent = SampleCpuPercent(process)
        };
    }

    private double SampleCpuPercent(
        Process process)
    {
        lock (_lock)
        {
            var cpu = process.TotalProcessorTime;
            var now = Stopwatch.GetTimestamp();

            var elapsed = Stopwatch.GetElapsedTime(_lastTicks, now);
            var percent = elapsed > TimeSpan.Zero
                ? (cpu - _lastCpu).TotalMilliseconds / elapsed.TotalMilliseconds * 100
                : 0;

            _lastCpu = cpu;
            _lastTicks = now;
            return Math.Round(percent, 1);
        }
    }
}
