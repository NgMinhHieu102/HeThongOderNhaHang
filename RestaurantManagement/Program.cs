using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Services;
using RestaurantManagement.Middleware;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Add global validation filter
    options.Filters.Add<ValidationActionFilter>();
});

// Add Entity Framework
builder.Services.AddDbContext<RestaurantDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Add custom services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<ITableService, TableService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IRevenueService, RevenueService>();

// Add validation service
builder.Services.AddScoped<IValidationService, ValidationService>();

// Add rate limiting services
builder.Services.AddRateLimiter(rateLimiterOptions =>
{
    // Configure reservation submission rate limiter: 5 requests per IP per hour
    rateLimiterOptions.AddFixedWindowLimiter(policyName: "reservation-limiter", options =>
    {
        options.PermitLimit = 5;
        options.Window = TimeSpan.FromHours(1);
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        options.QueueLimit = 0; // No queuing
    });

    // Configure menu request rate limiter: 20 requests per IP per minute
    rateLimiterOptions.AddFixedWindowLimiter(policyName: "menu-limiter", options =>
    {
        options.PermitLimit = 20;
        options.Window = TimeSpan.FromMinutes(1);
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        options.QueueLimit = 0; // No queuing
    });

    // Configure custom rejection response with Vietnamese message
    rateLimiterOptions.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        
        // Add Retry-After header
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = retryAfter.TotalSeconds.ToString();
        }

        // Set content type and write Vietnamese error message
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync(
            "Bạn đã gửi quá nhiều yêu cầu. Vui lòng thử lại sau.",
            cancellationToken);
    };
});

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();
    await DbSeeder.SeedAsync(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // Add global exception handling middleware
    app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
    app.UseHsts();
}
else
{
    // Add global exception handling middleware for development too
    app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
}

app.UseHttpsRedirection();
app.UseRouting();

// Add rate limiting middleware
app.UseRateLimiter();

// Add session middleware
app.UseSession();

// Add custom authentication middleware
app.UseMiddleware<AuthenticationMiddleware>();

app.UseAuthorization();

app.MapStaticAssets();

// Configure routing
// Public routes with friendly URLs (no authentication required)
app.MapControllerRoute(
    name: "public-menu",
    pattern: "menu",
    defaults: new { controller = "PublicMenu", action = "Index" });

app.MapControllerRoute(
    name: "public-menu-full",
    pattern: "PublicMenu/{action=Index}/{id?}",
    defaults: new { controller = "PublicMenu" });

app.MapControllerRoute(
    name: "public-reservation",
    pattern: "reservation/{action=Create}/{id?}",
    defaults: new { controller = "PublicReservation" });

app.MapControllerRoute(
    name: "public-reservation-full",
    pattern: "PublicReservation/{action=Create}/{id?}",
    defaults: new { controller = "PublicReservation" });

app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{action=Dashboard}/{id?}",
    defaults: new { controller = "Admin" });

app.MapControllerRoute(
    name: "employee",
    pattern: "Employee/{action=Dashboard}/{id?}",
    defaults: new { controller = "Employee" });

app.MapControllerRoute(
    name: "customer",
    pattern: "Customer/{action=Index}/{id?}",
    defaults: new { controller = "Customer" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=PublicMenu}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

// Make the implicit Program class public for testing
public partial class Program { }
