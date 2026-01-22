using AspNetCoreRateLimit;

namespace SMS.Api.Extensions;

/// <summary>
/// Extension methods for configuring security features
/// </summary>
public static class SecurityExtensions
{
    /// <summary>
    /// Adds rate limiting configuration
    /// </summary>
    public static IServiceCollection AddRateLimitingConfiguration(this IServiceCollection services)
    {
        services.Configure<IpRateLimitOptions>(options =>
        {
            options.EnableEndpointRateLimiting = true;
            options.StackBlockedRequests = false;
            options.HttpStatusCode = 429;
            options.RealIpHeader = "X-Real-IP";
            options.ClientIdHeader = "X-ClientId";
            options.GeneralRules = new List<RateLimitRule>
            {
                new RateLimitRule
                {
                    Endpoint = "POST:/api/auth/login",
                    Period = "1m",
                    Limit = 5 // 5 login attempts per minute per IP
                },
                new RateLimitRule
                {
                    Endpoint = "POST:/api/auth/register",
                    Period = "1h",
                    Limit = 3 // 3 registration attempts per hour per IP
                },
                new RateLimitRule
                {
                    Endpoint = "*",
                    Period = "1s",
                    Limit = 10 // 10 requests per second for all other endpoints
                },
                new RateLimitRule
                {
                    Endpoint = "*",
                    Period = "1m",
                    Limit = 100 // 100 requests per minute for all other endpoints
                }
            };
        });

        services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
        services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
        services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
        services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
        services.AddInMemoryRateLimiting();

        return services;
    }

    /// <summary>
    /// Adds CSRF protection (Anti-forgery)
    /// </summary>
    public static IServiceCollection AddCsrfProtection(this IServiceCollection services)
    {
        services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-XSRF-TOKEN";
            options.Cookie.Name = "XSRF-TOKEN";
            options.Cookie.HttpOnly = false; // Client needs to read this
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
        });

        return services;
    }
}
