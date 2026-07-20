using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RestaurantlyMvc.Data;

var builder = WebApplication.CreateBuilder(args);

// MVC + Areas (Admin) support
builder.Services.AddControllersWithViews();

// EF Core - auto-picks the provider from appsettings:
//   "Database:Provider" = "Sqlite"    -> local dev (default, zero setup, file-based)
//   "Database:Provider" = "SqlServer" -> production hosting on Somee (MS SQL Express)
// appsettings.Production.json overrides this to "SqlServer" automatically when the app
// runs in the Production environment (which is what IIS/Somee uses by default).
var dbProvider = builder.Configuration["Database:Provider"] ?? "Sqlite";
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (string.Equals(dbProvider, "SqlServer", StringComparison.OrdinalIgnoreCase))
        options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection"));
    else
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Cookie authentication (mirrors the simple session-based auth of the tutorial,
// but implemented with ASP.NET Core's built-in cookie scheme + role claims)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Cookie.Name = "Restaurantly.Auth";
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOrStaff", policy => policy.RequireRole("Admin", "Staff"));
});

// Session used to pass the pending reservation to the Payment flow
// (equivalent of react-router's `location.state` in the original SPA)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    SeedData.Initialize(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
