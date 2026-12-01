using System.Diagnostics;
using RealTimeDataDemo.Core;
using RealTimeDataDemo.Core.Services;
using RealTimeDataDemo.ServerSideEvents.Broadcasters;
using RealTimeDataDemo.ServerSideEvents.Endpoints;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddCore();
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, OrderEventsJsonContext.Default));

builder.Services.AddSingleton<OrderEventsBroadcaster>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<OrderEventsBroadcaster>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var startupMs = 0d;
app.Lifetime.ApplicationStarted.Register(() =>
{
    using var process = Process.GetCurrentProcess();
    startupMs = (DateTime.Now - process.StartTime).TotalMilliseconds;
});

app.MapOrderEvents();
app.MapGet("/sse/info", (ServerMetricsService metrics) =>
{
    return metrics.GetServerInfo("Server Side Events", startupMs);
});
app.MapPost("/sse/burst", (int rate, BurstService burst) =>
{
    burst.SetRate(rate);
    return Results.NoContent();
});

app.Run();


