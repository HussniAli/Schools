using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using SMS.Api.Middleware;

namespace SMS.Api.Extensions;

/// <summary>
/// Extension methods for configuring middleware pipeline
/// </summary>
public static class MiddlewareExtensions
{
    /// <summary>
    /// Configures the complete middleware pipeline
    /// </summary>
    public static WebApplication UseMiddlewarePipeline(this WebApplication app)
    {
        // Development-specific middleware
        if (app.Environment.IsDevelopment())
        {
            var apiVersionDescriptionProvider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
            
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                // Generate Swagger endpoints for each API version
                foreach (var description in apiVersionDescriptionProvider.ApiVersionDescriptions)
                {
                    c.SwaggerEndpoint(
                        $"/swagger/{description.GroupName}/swagger.json",
                        $"SMS API {description.GroupName.ToUpperInvariant()}");
                }
                
                // Set default to first version
                c.RoutePrefix = "swagger";
            });
        }

        // HTTPS redirection
        app.UseHttpsRedirection();

        // Security headers - Must be early in the pipeline
        app.UseMiddleware<SecurityHeadersMiddleware>();

        // Static files
        app.UseStaticFiles();

        // CORS
        app.UseCors("AllowAngularApp");

        // Rate limiting - Before authentication
        app.UseIpRateLimiting();

        // Authentication & Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Custom error handling
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseMiddleware<CorrelationIdMiddleware>();

        // Endpoints
        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }
}
