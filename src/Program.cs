using System.Diagnostics.Metrics;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// 1. Service Metadata (Resource)
var resourceBuilder = ResourceBuilder.CreateDefault()
    .AddService("MyDotNetService", serviceVersion: "1.0.0");

// 2. Configure Logging (Logs -> OTel Collector)
builder.Logging.ClearProviders();
builder.Logging.AddOpenTelemetry(logging =>
{
    logging.SetResourceBuilder(resourceBuilder);
    logging.IncludeScopes = true;
    logging.IncludeFormattedMessage = true;
    logging.AddOtlpExporter(); // Default: http://localhost:4317
});

// 3. Configure Metrics (Metrics -> OTel Collector)
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics =>
    {
        metrics.SetResourceBuilder(resourceBuilder)
               .AddAspNetCoreInstrumentation() // Kestrel request metrics
               .AddRuntimeInstrumentation()    // Memory, CPU, GC metrics
               .AddOtlpExporter();
    });

var app = builder.Build();

// --- ENDPOINTS ---

var logger = app.Logger;

// Normal Hello Endpoint
app.MapGet("/", () => 
{
    logger.LogInformation("Root endpoint called. Status: Healthy.");
    return "Hello DevOps World!";
});

// CPU Stress Endpoint
app.MapGet("/cpu-stress", () => 
{
    logger.LogWarning("CPU Stress test started!");
    var startTime = DateTime.Now;
    while ((DateTime.Now - startTime).TotalSeconds < 5)
    {
        // CPU yakan gereksiz işlem
        _ = Math.Sqrt(new Random().NextDouble() * 10000);
    }
    logger.LogInformation("CPU Stress test finished.");
    return "CPU stressed for 5 seconds.";
});

// Memory Stress Endpoint (Memory Leak Simulation)
var memoryHog = new List<byte[]>();
app.MapGet("/memory-stress", () => 
{
    logger.LogWarning("Allocating 50MB of memory...");
    // 50 MB allocation
    memoryHog.Add(new byte[1024 * 1024 * 50]); 
    return $"Total allocated chunks: {memoryHog.Count}";
});

// Deadlock Endpoint
app.MapGet("/deadlock", () => 
{
    logger.LogError("Deadlock simulation initiated. This request will hang.");
    
    var lockA = new object();
    var lockB = new object();

    var task1 = Task.Run(() => {
        lock (lockA) {
            Thread.Sleep(100);
            lock (lockB) { } // Waits for B
        }
    });

    var task2 = Task.Run(() => {
        lock (lockB) {
            Thread.Sleep(100);
            lock (lockA) { } // Waits for A
        }
    });

    Task.WaitAll(task1, task2); // Deadlock here
    return "You will never see this message.";
});

app.Run();