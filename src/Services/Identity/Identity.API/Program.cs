using FluentValidation;
using FluentValidation.AspNetCore;
using Identity.Domain.Entities;
using Identity.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .Enrich.WithProperty("Service", "IdentityService")
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/IdentityService-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Service}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("{Service} starting up", "IdentityService");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddHostedService<Identity.API.BackgroundServices.RabbitMQListenerService>();
builder.Services.AddControllers();

// Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by a space and your JWT token"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Database Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity Configuration
builder.Services.AddIdentity<User, Role>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
    options.Lockout.MaxFailedAccessAttempts = 5;

    // User settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Register TokenService
builder.Services.AddScoped<Identity.API.Services.ITokenService, Identity.API.Services.TokenService>();

// JWT Authentication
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

// CORS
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

    // Configure the HTTP request pipeline
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        // Log registered routes in development
        var endpoints = app.Services.GetService<Microsoft.AspNetCore.Routing.EndpointDataSource>();
        if (endpoints != null)
        {
            var routes = endpoints.Endpoints
                .OfType<Microsoft.AspNetCore.Routing.RouteEndpoint>()
                .Select(e => e.RoutePattern.RawText)
                .ToList();
            Log.Information("Registered {RouteCount} API routes", routes.Count);
        }
    }

    app.UseHttpsRedirection();

    app.UseMiddleware<Identity.API.Middleware.CorrelationIdMiddleware>();
    app.UseMiddleware<Identity.API.Middleware.GlobalExceptionMiddleware>();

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
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    // Seed roles and demo users
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        for (var retry = 0; retry < 10; retry++)
        {
            try { db.Database.Migrate(); break; }
            catch (Exception ex) when (retry < 9)
            {
                Log.Warning("DB not ready (attempt {R}/10): {M}. Retrying in 5s...", retry + 1, ex.Message);
                Thread.Sleep(5000);
            }
        }

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var defaultTenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        // Ensure all roles exist
        foreach (var roleName in new[] { "Admin", "Manager", "Technician" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new Role
                {
                    Name = roleName,
                    CreatedAt = DateTime.UtcNow,
                    TenantId = defaultTenantId
                });
            }
        }

        // Seed demo users
        var demoUsers = new[]
        {
            (Email: "admin@gmao.com",   Password: "Admin@123",   FirstName: "Admin",   LastName: "System",  RoleName: "Admin"),
            (Email: "manager@gmao.com", Password: "Manager@123", FirstName: "Manager", LastName: "Demo",    RoleName: "Manager"),
            (Email: "tech@gmao.com",    Password: "Tech@123",    FirstName: "Tech",    LastName: "Demo",    RoleName: "Technician"),
        };

        foreach (var (Email, Password, FirstName, LastName, RoleName) in demoUsers)
        {
            var existingUser = await userManager.FindByEmailAsync(Email);
            if (existingUser == null)
            {
                var newUser = new User
                {
                    UserName = Email, Email = Email,
                    FirstName = FirstName, LastName = LastName,
                    TenantId = defaultTenantId,
                    IsActive = true, EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(newUser, Password);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(newUser, RoleName);
            }
            else
            {
                // Reset password so demo credentials always work
                var token = await userManager.GeneratePasswordResetTokenAsync(existingUser);
                await userManager.ResetPasswordAsync(existingUser, token, Password);

                // Ensure active
                existingUser.IsActive = true;
                existingUser.EmailConfirmed = true;
                await userManager.UpdateAsync(existingUser);

                // Ensure correct role
                var existingRoles = await userManager.GetRolesAsync(existingUser);
                if (!existingRoles.Contains(RoleName))
                {
                    await userManager.RemoveFromRolesAsync(existingUser, existingRoles);
                    await userManager.AddToRoleAsync(existingUser, RoleName);
                }
            }
        }

        Log.Information("Identity seed complete: roles and demo users ready");
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "{Service} terminated unexpectedly", "IdentityService");
}
finally
{
    Log.CloseAndFlush();
}