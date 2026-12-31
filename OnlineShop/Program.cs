using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Services;

// Prices and dates are shown in the same format on every computer: $1,299.00 and December 28, 2026
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");

// The server calls the AI service over IPv4. On a network that announces IPv6 but cannot route it,
// the call would otherwise wait for a long time before it falls back to IPv4.
AppContext.SetSwitch("System.Net.DisableIPv6", true);

var builder = WebApplication.CreateBuilder(args);

// MVC. Every POST form is checked for an anti-forgery token automatically.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// The database: Entity Framework Core with SQLite. The connection string is in appsettings.json.
builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Session: remembers who is logged in. The browser keeps only a cookie with the session identifier.
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// The shopping cart (it reads the session, so it needs the HttpContext), and the service that calls the external AI API
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SiteText>();
builder.Services.AddScoped<CartService>();
builder.Services.AddHttpClient<AiService>();

var app = builder.Build();

// The database is created and filled with the first data when the site runs for the first time
using (var scope = app.Services.CreateScope())
{
    ShopDbContext db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db, app.Environment.WebRootPath);
}

// A page for errors, and for addresses that do not exist (status code 404)
app.UseExceptionHandler("/Home/Error");
app.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}");

app.UseHttpsRedirection();   // http:// requests are moved to https://
app.UseStaticFiles();        // files of the wwwroot folder: css, js, images

app.UseRouting();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
