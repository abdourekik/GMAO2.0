using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using Planning.API;
using Hangfire.Dashboard;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Planning.API.Middleware;
using Planning.Infrastructure.Data;
using Planning.Infrastructure.Jobs;
using Planning.Infrastructure.Messaging;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .MinimumLevel.Override("Hangfire", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithThreadId()
    .Enrich.WithProperty("Service", "PlanningService")
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/PlanningService-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("{Service} starting up", "PlanningService");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    // ─── Controllers ──────────────────────────────────────────────────────────

    builder.Services.AddControllers();

    // ─── FluentValidation ─────────────────────────────────────────────────────

    builder.Services.AddFluentValidationAutoValidation();
    builder.Services.AddFluentValidationClientsideAdapters();
    builder.Services.AddValidatorsFromAssemblyContaining<Program>();

    // ─── Swagger / OpenAPI ────────────────────────────────────────────────────

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Planning Service API",
            Version = "v1",
            Description = "GMAO 2.0 - Maintenance Planning & Scheduling microservice"
        });

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT token from Identity Service"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    // ─── Database ─────────────────────────────────────────────────────────────

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    builder.Services.AddDbContext<PlanningDbContext>(options =>
        options.UseSqlServer(connectionString));

    // ─── Hangfire ─────────────────────────────────────────────────────────────

    builder.Services.AddHangfire(config => config
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.Zero,
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true
        }));

    builder.Services.AddHangfireServer(options =>
    {
        options.WorkerCount = builder.Configuration.GetValue<int>("Hangfire:WorkerCount", 2);
        options.Queues = new[] { "planning", "default" };
    });

    // ─── Application Services ─────────────────────────────────────────────────

    builder.Services.AddSingleton<IMessagePublisher, MessagePublisher>();
    builder.Services.AddScoped<ScheduleExecutionJob>();

    // ─── JWT Authentication ───────────────────────────────────────────────────

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        var jwtSettings = builder.Configuration.GetSection("JwtSettings");
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(jwtSettings["Secret"]!))
        };
    });

    // ─── CORS ─────────────────────────────────────────────────────────────────

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    // ─── Health Checks ────────────────────────────────────────────────────────

    builder.Services.AddHealthChecks()
        .AddCheck("sql_server", () =>
        {
            try
            {
                using var connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
                connection.Open();
                return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("SQL Server is reachable");
            }
            catch (Exception ex)
            {
                return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy($"SQL Server unreachable: {ex.Message}");
            }
        }, tags: new[] { "ready" })
        .AddCheck("memory", () =>
        {
            var allocated = GC.GetTotalMemory(forceFullCollection: false);
            var threshold = 1024L * 1024L * 1024L; // 1 GB
            return allocated < threshold
                ? Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy($"Memory: {allocated / 1024 / 1024} MB")
                : Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Degraded($"Memory: {allocated / 1024 / 1024} MB");
        }, tags: new[] { "live" });
    // ─── Build app ────────────────────────────────────────────────────────────

    var app = builder.Build();

    // Apply database migrations on startup
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<PlanningDbContext>();
        for (var retry = 0; retry < 10; retry++)
        {
            try { db.Database.Migrate(); break; }
            catch (Exception ex) when (retry < 9)
            {
                Log.Warning("DB not ready (attempt {R}/10): {M}. Retrying in 5s...", retry + 1, ex.Message);
                Thread.Sleep(5000);
            }
        }
        await DataSeeder.SeedAsync(db);
        Log.Information("GMAO_Planning database migrations applied successfully");
    }

    // ─── Middleware pipeline ──────────────────────────────────────────────────

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Planning Service API v1");
        });
    }

    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<GlobalExceptionMiddleware>();

 app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.ToString());
        if (httpContext.Request.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
        {
            var value = correlationId.ToString();
            if (!string.IsNullOrEmpty(value))
            {
                diagnosticContext.Set("CorrelationId", value);
            }
        }
    };
});
    app.UseCors("AllowAll");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    // ─── Health Check Endpoints ───────────────────────────────────────────────

    app.MapHealthChecks("/health");
    app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready")
    });
    app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = _ => false
    });

    // ─── Hangfire Dashboard ───────────────────────────────────────────────────
    // Note: Hangfire Server is already running from builder.Services.AddHangfireServer()

    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new AllowAllDashboardAuthorizationFilter() }
    });

    // ─── Register Recurring Jobs ──────────────────────────────────────────────

    using (var scope = app.Services.CreateScope())
    {
        var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
        
        recurringJobManager.AddOrUpdate<ScheduleExecutionJob>(
            recurringJobId: "execute-due-schedules",
            methodCall: job => job.ExecuteDueSchedulesAsync(),
            cronExpression: "* * * * *",  // every minute
            queue: "planning");

        Log.Information("Registered recurring job: execute-due-schedules (runs every minute)");
    }

    Log.Information("{Service} configured and ready on port 5284", "PlanningService");
    Log.Information("Hangfire Dashboard: http://localhost:5284/hangfire");
    Log.Information("Swagger UI: http://localhost:5284/swagger");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "{Service} terminated unexpectedly", "PlanningService");
}
finally
{
    Log.CloseAndFlush();
}

// ─── Hangfire Dashboard Authorization Filter ─────────────────────────────────

public class AllowAllDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        // Allow all in development - in production you'd check authentication
        return true;
    }
}