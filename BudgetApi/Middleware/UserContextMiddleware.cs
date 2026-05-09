using Microsoft.AspNetCore.Http;

/*
  
Usage:

var userContext = HttpContext.Items["UserContext"] as UserContext;
    if (userContext == null)
        return Unauthorized();
 
Attributes:
UserId
Email
Username
 
*/



namespace BudgetApi.Middleware
{
    public class UserContextMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<UserContextMiddleware> _logger;

        public UserContextMiddleware(RequestDelegate next, ILogger<UserContextMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var userId = context.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value
                ?? context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var email = context.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn")?.Value;
            var username = email;

            if (!string.IsNullOrEmpty(userId))
            {
                _logger.LogDebug("Setting UserContext for User: {UserId}", userId);
                var userContext = new UserContext
                {
                    AzureAdUserId = userId,
                    Email = email,
                    Username = username
                };
                context.Items["UserContext"] = userContext;
            }
            else
            {
                _logger.LogWarning("No valid user identifier found in claims");
            }

            await _next(context);
        }
    }

    public class UserContext
    {
        public string AzureAdUserId { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
    }

    // Extension method to make the middleware registration cleaner
    public static class UserContextMiddlewareExtensions
    {
        public static IApplicationBuilder UseUserContext(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserContextMiddleware>();
        }
    }
}