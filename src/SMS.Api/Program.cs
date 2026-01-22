using Serilog;
using SMS.Api.Converters;
using SMS.Api.Extensions;
using SMS.Application.Mapping;

// ============================================================================
// Configure Serilog (Logging)
// ============================================================================
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .Build())
    .WriteTo.Console()
    .WriteTo.File("logs/sms-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting School Management System API");

    var builder = WebApplication.CreateBuilder(args);

    // Configure Serilog
    builder.Host.UseSerilog();

    // ============================================================================
    // Register Services (Dependency Injection)
    // ============================================================================

    // Controllers with JSON configuration
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter(System.Text.Json.JsonNamingPolicy.CamelCase));
            options.JsonSerializerOptions.Converters.Add(new TimeOnlyJsonConverter());
            options.JsonSerializerOptions.Converters.Add(new DateTimeJsonConverter());
        });

    builder.Services.AddEndpointsApiExplorer();

    // Database
    builder.Services.AddDatabaseConfiguration(builder.Configuration);

    // Authentication & Authorization
    builder.Services.AddIdentityConfiguration();
    builder.Services.AddJwtAuthentication(builder.Configuration);

    // Security Features
    builder.Services.AddCsrfProtection();
    builder.Services.AddRateLimitingConfiguration();

    // API Configuration
    builder.Services.AddApiVersioningConfiguration();
    builder.Services.AddCorsConfiguration(builder.Configuration);
    builder.Services.AddSwaggerConfiguration();

    // AutoMapper
    builder.Services.AddAutoMapper(typeof(MappingProfile));

    // Application Services
    builder.Services.AddApplicationServices();
    builder.Services.AddCachingServices();
    builder.Services.AddHealthChecksConfiguration();

    // ============================================================================
    // Build Application
    // ============================================================================
    var app = builder.Build();

    // ============================================================================
    // Initialize Database
    // ============================================================================
    await app.InitializeDatabaseAsync();

    // ============================================================================
    // Configure Middleware Pipeline
    // ============================================================================
    app.UseMiddlewarePipeline();

    // ============================================================================
    // Run Application
    // ============================================================================
    Log.Information("School Management System API started successfully");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

