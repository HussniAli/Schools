using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Auth;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// User login - Returns access token and stores refresh token in HttpOnly cookie
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);
        
        // Store refresh token in HttpOnly cookie (secure, XSS-proof)
        SetRefreshTokenCookie(result.RefreshToken, result.ExpiresAt.AddDays(30));
        
        // Clear refresh token from response body for security
        result.RefreshToken = string.Empty;
        
        var response = ApiResponse<LoginResponseDto>.SuccessResponse(result, "Login successful");
        response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
        return Ok(response);
    }

    /// <summary>
    /// Refresh access token using HttpOnly cookie
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public async Task<IActionResult> Refresh()
    {
        // Get refresh token from HttpOnly cookie
        var refreshToken = Request.Cookies["refreshToken"];
        
        if (string.IsNullOrEmpty(refreshToken))
        {
            // Log all cookies for debugging (in development only)
            var allCookies = string.Join(", ", Request.Cookies.Keys);
            _logger.LogWarning(
                "Refresh token not found in cookie. Request origin: {Origin}, Cookies present: {Cookies}, IsHttps: {IsHttps}",
                Request.Headers["Origin"].ToString(),
                allCookies,
                Request.IsHttps
            );
            return Unauthorized(ApiResponse<object>.FailureResponse("Refresh token is required"));
        }
        
        var refreshRequest = new RefreshTokenRequestDto { RefreshToken = refreshToken };
        var result = await _authService.RefreshTokenAsync(refreshRequest);
        
        // Update refresh token cookie with new token (rotation)
        SetRefreshTokenCookie(result.RefreshToken, result.ExpiresAt.AddDays(30));
        
        // Clear refresh token from response body for security
        result.RefreshToken = string.Empty;
        
        var response = ApiResponse<LoginResponseDto>.SuccessResponse(result, "Token refreshed successfully");
        response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
        return Ok(response);
    }

    /// <summary>
    /// Logout - Revokes refresh token and clears cookie
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    public async Task<IActionResult> Logout()
    {
        // Get refresh token from HttpOnly cookie
        var refreshToken = Request.Cookies["refreshToken"];
        
        if (!string.IsNullOrEmpty(refreshToken))
        {
            await _authService.RevokeTokenAsync(refreshToken);
        }
        
        // Clear refresh token cookie
        Response.Cookies.Delete("refreshToken", new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = Request.IsHttps ? SameSiteMode.None : SameSiteMode.Lax,
            Path = "/"
        });
        
        var response = ApiResponse<bool>.SuccessResponse(true, "Logged out successfully");
        response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
        return Ok(response);
    }
    
    /// <summary>
    /// Helper method to set refresh token in HttpOnly cookie
    /// </summary>
    private void SetRefreshTokenCookie(string refreshToken, DateTime expires)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,        // Cannot be accessed by JavaScript (XSS protection)
            Secure = Request.IsHttps,  // Require HTTPS for secure cookies
            // Use None for cross-origin requests (frontend on different port)
            // When Secure=true, SameSite=None is required for cross-origin cookies
            SameSite = Request.IsHttps ? SameSiteMode.None : SameSiteMode.Lax,
            Expires = expires,
            Path = "/"              // Available for all paths
        };
        
        Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
    }

    /// <summary>
    /// Register new user (Admin only)
    /// </summary>
    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<UserInfoDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        var result = await _authService.RegisterAsync(request);
        var response = ApiResponse<UserInfoDto>.SuccessResponse(result, "User registered successfully");
        response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
        return Ok(response);
    }

    /// <summary>
    /// Get current user info
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserInfoDto>), 200)]
    public async Task<IActionResult> GetMe()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<object>.FailureResponse("User not authenticated"));
        }

        var result = await _authService.GetUserInfoAsync(userId);
        var response = ApiResponse<UserInfoDto>.SuccessResponse(result);
        response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
        return Ok(response);
    }
}


