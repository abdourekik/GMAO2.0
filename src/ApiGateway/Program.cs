using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .Enrich.WithProperty("Service", "ApiGateway")
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/ApiGateway-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("{Service} starting up", "ApiGateway");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    builder.Services.AddReverseProxy()
        .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

    var app = builder.Build();

    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            if (httpContext.Request.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
            {
                diagnosticContext.Set("CorrelationId", correlationId.ToString());
            }
        };
    });

    app.UseCors("AllowAll");
    app.UseWebSockets(); // Required for YARP to forward SignalR WebSocket connections
    app.MapReverseProxy();

    app.MapGet("/health", () => Results.Ok(new
    {
        status = "healthy",
        service = "API Gateway",
        timestamp = DateTime.UtcNow,
        version = "2.0",
        routes = new[]
        {
            "/identity/* → Identity Service (port 5164)",
            "/equipment/* → Equipment Service (port 5279)",
            "/workorder/* → WorkOrder Service (port 5280)",
            "/notifications/* → Notification Service (port 5281)",
            "/inventory/* → Inventory Service (port 5282)"
        },
        services = new
        {
            identity = "http://localhost:5164",
            equipment = "http://localhost:5279",
            workOrder = "http://localhost:5280",
            notifications = "http://localhost:5281",
            inventory = "http://localhost:5282"
        }
    }));

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "{Service} terminated unexpectedly", "ApiGateway");
}
finally
{
    Log.CloseAndFlush();
}