using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using OceanaAura.Application;
using OceanaAura.Application.Contracts.Email;
using OceanaAura.Application.Models.Email;
using OceanaAura.Identity;
using OceanaAura.Infrastructure;
using OceanaAura.Persistence;
using OceanaAura.Web.Extensions;
using OceanaAura.Web.Models;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Keep cookie and antiforgery keys across application-pool recycles.
var keyPath = builder.Configuration["DataProtection:KeyPath"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtectionKeys");
var dataProtection = builder.Services.AddDataProtection()
    .SetApplicationName("OceanaAura")
    .PersistKeysToFileSystem(new DirectoryInfo(keyPath));
if (OperatingSystem.IsWindows())
{
    dataProtection.ProtectKeysWithDpapi(protectToLocalMachine: true);
}

// Add services to the container.
builder.Services.AddRazorPages(); // Adds Razor Pages support, necessary for rendering views
builder.Services.AddControllersWithViews(); // Ensures MVC and ViewEngine are available
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig
    .WriteTo.Console()
    .ReadFrom.Configuration(context.Configuration));

builder.Services.AddApplicationServices();
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddScoped<CalculateOrder>();
builder.Services.AddScoped<OceanaAura.Application.Contracts.CalculateOrder>(); // Ensure this line is present
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

// Add Session services
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout as needed
    options.Cookie.HttpOnly = true; // Make the session cookie HTTP only (more secure)
    options.Cookie.IsEssential = true; // Mark the session cookie as essential for the app
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("all", builder => builder.AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod());
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = context =>
    {
        context.Context.Response.Headers.CacheControl = "public,max-age=604800";
    }
});
//var maintenanceMode = builder.Configuration.GetValue<bool>("MaintenanceMode");

//if (maintenanceMode)
//{
//    app.Use(async (context, next) =>
//    {
//        var path = context.Request.Path.Value?.ToLower();

//        if (path != null &&
//           (path.StartsWith("/maintenance") ||
//            path.StartsWith("/admin") ||
//            path.StartsWith("/auth") ||
//            path.StartsWith("/bottleinventory") ||
//            path.StartsWith("/customizeinventory") ||
//            path.StartsWith("/css") ||
//            path.StartsWith("/js") ||
//            path.StartsWith("/images") ||
//            path.StartsWith("/lib") ||
//            path.StartsWith("/favicon")))
//        {
//            await next();
//            return;
//        }

//        context.Response.Redirect("/maintenance");
//    });
//}
// Ensure session middleware is placed here, before routing
app.UseSession(); // Enable session

// Render a branded page for unmatched routes and explicit NotFound results.
app.UseStatusCodePagesWithReExecute("/404");

app.UseRouting();

app.UseCors("all");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
