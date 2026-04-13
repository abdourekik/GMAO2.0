using Document.API.Middleware;
using Document.Infrastructure.Data;
using Document.Infrastructure.Messaging;
using Document.Infrastructure.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithThreadId()
    .Enrich.WithProperty("Service", "DocumentService")
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/DocumentService-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("{Service} starting up", "DocumentService");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    // ─── File Upload Limits ───────────────────────────────────────────────────

    var maxFileSizeBytes = builder.Configuration.GetValue<long>("FileUpload:MaxFileSizeBytes", 52_428_800);

    builder.WebHost.ConfigureKestrel(options =>
    {
        options.Limits.MaxRequestBodySize = maxFileSizeBytes;
    });

    builder.Services.Configure<FormOptions>(options =>
    {
        options.MultipartBodyLengthLimit = maxFileSizeBytes;
    });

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
            Title = "Document Service API",
            Version = "v1",
            Description = "GMAO 2.0 - Document management & file storage microservice"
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

    builder.Services.AddDbContext<DocumentDbContext>(options =>
        options.UseSqlServer(connectionString));

    // ─── Application Services ─────────────────────────────────────────────────

    builder.Services.AddSingleton<IFileStorageService, MinIOFileStorageService>();
    builder.Services.AddSingleton<IMessagePublisher, MessagePublisher>();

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
            var threshold = 1024L * 1024L * 1024L;
            return allocated < threshold
                ? Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy($"Memory: {allocated / 1024 / 1024} MB")
                : Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Degraded($"Memory: {allocated / 1024 / 1024} MB");
        }, tags: new[] { "live" });

    // ─── Build app ────────────────────────────────────────────────────────────

    var app = builder.Build();

    // Apply database migrations on startup
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<DocumentDbContext>();
        for (var retry = 0; retry < 10; retry++)
        {
            try { db.Database.Migrate(); break; }
            catch (Exception ex) when (retry < 9)
            {
                Log.Warning("DB not ready (attempt {R}/10): {M}. Retrying in 5s...", retry + 1, ex.Message);
                Thread.Sleep(5000);
            }
        }
        Log.Information("GMAO_Document database migrations applied successfully");
    }

    // ─── Middleware pipeline ──────────────────────────────────────────────────

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Document Service API v1");
        });
    }

    app.MapHealthChecks("/health");
    app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready")
    });
    app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("live")
    });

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
                    diagnosticContext.Set("CorrelationId", value);
            }
        };
    });

    app.UseCors("AllowAll");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    Log.Information("{Service} configured and ready on port 5285", "DocumentService");
    Log.Information("Max file upload size: {MaxSize} MB", maxFileSizeBytes / 1024 / 1024);

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "{Service} terminated unexpectedly", "DocumentService");
}
finally
{
    Log.CloseAndFlush();
}
