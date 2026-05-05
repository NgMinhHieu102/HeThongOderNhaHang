using RestaurantManagement.Services;

namespace RestaurantManagement.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAuthService authService)
        {
            var path = context.Request.Path.Value?.ToLower();
            
            // Skip authentication for login page and static files
            if (path != null && (path.StartsWith("/auth/login") || 
                                path.StartsWith("/lib/") || 
                                path.StartsWith("/css/") || 
                                path.StartsWith("/js/") || 
                                path.StartsWith("/images/") ||
                                path.Contains("favicon")))
            {
                await _next(context);
                return;
            }

            var session = context.Session;
            var userId = session.GetString("UserId");

            // If user is not logged in and trying to access protected pages
            if (string.IsNullOrEmpty(userId) && !IsPublicPath(path))
            {
                context.Response.Redirect("/Auth/Login");
                return;
            }

            // If user is logged in, validate session
            if (!string.IsNullOrEmpty(userId))
            {
                var isValidSession = await authService.ValidateSessionAsync(userId);
                if (!isValidSession)
                {
                    session.Clear();
                    context.Response.Redirect("/Auth/Login");
                    return;
                }
            }

            await _next(context);
        }

        private static bool IsPublicPath(string? path)
        {
            if (string.IsNullOrEmpty(path))
                return false;

            var publicPaths = new[]
            {
                "/",
                "/home",
                "/home/index",
                "/home/privacy",
                "/auth/login",
                "/auth/accessdenied",
                "/menu",
                "/publicmenu",
                "/reservation",
                "/publicreservation"
            };

            return publicPaths.Any(p => path.StartsWith(p));
        }
    }
}