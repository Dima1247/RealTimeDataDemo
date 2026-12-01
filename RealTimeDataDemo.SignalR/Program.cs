using System.Diagnostics;
using System.Text.Json.Serialization;
using RealTimeDataDemo.Core;
using RealTimeDataDemo.Core.Services;
using RealTimeDataDemo.SignalR.Broadcasters;
using RealTimeDataDemo.SignalR.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCore();
builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
        options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddHostedService<OrderEventsBroadcaster>();

var app = builder.Build();

var startupMs = 0d;
app.Lifetime.ApplicationStarted.Register(() =>
{
    using var process = Process.GetCurrentProcess();
    startupMs = (DateTime.Now - process.StartTime).TotalMilliseconds;
});

app.MapHub<OrderHub>(OrderHub.Route);
app.MapGet("/hubs/info", (ServerMetricsService metrics) =>
{
    return metrics.GetServerInfo("SignalR", startupMs);
});
app.MapPost("/hubs/burst", (int rate, BurstService burst) =>
{
    burst.SetRate(rate);
    return Results.NoContent();
});

app.Run();

