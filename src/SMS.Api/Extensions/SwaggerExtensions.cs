using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;

namespace SMS.Api.Extensions;

/// <summary>
/// Extension methods for configuring Swagger/OpenAPI
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// Adds Swagger/OpenAPI configuration with JWT support and API versioning
    /// </summary>
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            // Custom schema ID generator to handle duplicate class names in different namespaces
            // This ensures unique schema IDs by using fully qualified type names and handling generics
            options.CustomSchemaIds(type =>
            {
                try
                {
                    return GetSchemaId(type);
                }
                catch
                {
                    return type.Name;
                }
            });

            // Local function to recursively build unique schema IDs
            static string GetSchemaId(Type type)
            {
                if (type.IsGenericType)
                {
                    var baseName = type.Name.Contains('`') 
                        ? type.Name.Substring(0, type.Name.IndexOf('`')) 
                        : type.Name;
                        
                    var genericArguments = type.GetGenericArguments();
                    var genericArgsNames = string.Join("", genericArguments.Select(arg => GetSchemaId(arg)));
                    
                    return $"{baseName}Of{genericArgsNames}";
                }
                
                // For non-generic types, use the name. 
                // We'll use the namespace-qualified name if it's in our application to ensure uniqueness
                // but keep it simple for system types.
                var name = type.FullName ?? type.Name;
                
                if (name.Contains(','))
                    name = name.Split(',')[0];
                
                name = name.Replace("+", ".");
                
                // If it's a common system type, just use the name
                if (name.StartsWith("System."))
                {
                    return type.Name;
                }

                // Shorten common application namespaces for cleaner schema IDs
                if (name.StartsWith("SMS.Application.DTOs."))
                {
                    return name.Replace("SMS.Application.DTOs.", "");
                }
                
                if (name.StartsWith("SMS.Application.Common."))
                {
                    return name.Replace("SMS.Application.Common.", "");
                }
                
                return name;
            }

            // JWT Authorization in Swagger
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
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

        // Configure Swagger documents for each API version
        services.ConfigureOptions<ConfigureSwaggerOptions>();

        return services;
    }
}

/// <summary>
/// Configures Swagger documents for each discovered API version
/// </summary>
internal class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;

    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
    {
        _provider = provider;
    }

    public void Configure(SwaggerGenOptions options)
    {
        try
        {
            // Add a swagger document for each discovered API version
            if (_provider?.ApiVersionDescriptions != null && _provider.ApiVersionDescriptions.Any())
            {
                foreach (var description in _provider.ApiVersionDescriptions)
                {
                    options.SwaggerDoc(description.GroupName, new OpenApiInfo
                    {
                        Title = "School Management System API",
                        Version = description.ApiVersion.ToString(),
                        Description = "API for School Management System",
                        Contact = new OpenApiContact
                        {
                            Name = "SMS Team",
                            Email = "support@sms.com"
                        }
                    });
                }
            }
        }
        catch
        {
            // If error occurs, continue to add default document
        }

        // Always ensure at least one Swagger document exists (fallback)
        // Check if v1 already exists to avoid duplicates
        var hasV1 = false;
        try
        {
            if (_provider?.ApiVersionDescriptions != null)
            {
                hasV1 = _provider.ApiVersionDescriptions.Any(d => d.GroupName == "v1");
            }
        }
        catch
        {
            // Ignore errors when checking
        }

        if (!hasV1)
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "School Management System API",
                Version = "1.0",
                Description = "API for School Management System",
                Contact = new OpenApiContact
                {
                    Name = "SMS Team",
                    Email = "support@sms.com"
                }
            });
        }
    }
}
