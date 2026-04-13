using Integration.API;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using Integration.API.Middleware;
using Integration.API.Services;
using Integration.Infrastructure.Data;
using Integration.Infrastructure.Services;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithThreadId()
    .Enrich.WithProperty("Service", "IntegrationService")
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/IntegrationService-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("{Service} starting up", "IntegrationService");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    // ─── Controllers ──────────────────────────────────────────────────────────

    builder.Services.AddControllers();

    // ─── Swagger / OpenAPI ────────────────────────────────────────────────────

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Integration Service API",
            Version = "v1",
            Description = "GMAO 2.0 – Webhooks, Email, and Data Export microservice"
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
    builder.Services.AddDbContext<IntegrationDbContext>(options =>
        options.UseSqlServer(connectionString));

    // ─── Application Services ─────────────────────────────────────────────────

    // WebhookDeliveryService is both a background service and injectable interface
    builder.Services.AddSingleton<WebhookDeliveryService>();
    builder.Services.AddSingleton<IWebhookDeliveryService>(
        sp => sp.GetRequiredService<WebhookDeliveryService>());
    builder.Services.AddHostedService(
        sp => sp.GetRequiredService<WebhookDeliveryService>());

    builder.Services.AddScoped<IEmailService, EmailService>();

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
            policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
        });
    });

    // ─── Health Checks ────────────────────────────────────────────────────────

    builder.Services.AddHealthChecks()
        .AddCheck("sql_server", () =>
        {
            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
                conn.Open();
                return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("SQL Server reachable");
            }
            catch (Exception ex)
            {
                return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy($"SQL Server: {ex.Message}");
            }
        }, tags: new[] { "ready" })
        .AddCheck("memory", () =>
        {
            var mb = GC.GetTotalMemory(false) / 1024 / 1024;
            return mb < 1024
                ? Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy($"Memory: {mb} MB")
                : Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Degraded($"Memory: {mb} MB");
        }, tags: new[] { "live" });

    // ─── Build app ────────────────────────────────────────────────────────────

    var app = builder.Build();

    // Auto-create database
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<IntegrationDbContext>();
        for (var retry = 0; retry < 10; retry++)
        {
            try { db.Database.EnsureCreated(); break; }
            catch (Exception ex) when (retry < 9)
            {
                Log.Warning("DB not ready (attempt {R}/10): {M}. Retrying in 5s...", retry + 1, ex.Message);
                Thread.Sleep(5000);
            }
        }
        await DataSeeder.SeedAsync(db);
        Log.Information("GMAO_Integration database ready");
    }

    // ─── Middleware pipeline ──────────────────────────────────────────────────

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Integration Service API v1"));
    }

    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<GlobalExceptionMiddleware>();

    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            if (httpContext.Request.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
            {
                var value = correlationId.ToString();
                if (!string.IsNullOrEmpty(value))
                    diagnosticContext.Set("CorrelationId", (object)value!);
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

    Log.Information("{Service} configured and ready on port 5288", "IntegrationService");
    Log.Information("Swagger UI: http://localhost:5288/swagger");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "{Service} terminated unexpectedly", "IntegrationService");
}
finally
{
    Log.CloseAndFlush();
}
