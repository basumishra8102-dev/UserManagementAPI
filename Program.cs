
using UserManagementAPI.Services;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register User Service
builder.Services.AddSingleton<UserService>();

// Build application
var app = builder.Build();

// Custom middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

// HTTPS redirection
app.UseHttpsRedirection();

// Map API controllers
app.MapControllers();

// Run application
app.Run();
