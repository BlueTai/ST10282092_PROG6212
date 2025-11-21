using Microsoft.EntityFrameworkCore;
using ST10282092_PROG6212_POE.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
    });

// 1. Add Session Services (Required for Part 3 Login/Auth)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session expires after 30 mins
    options.Cookie.HttpOnly = true; // Prevents client-side scripts from accessing the cookie
    options.Cookie.IsEssential = true; // Required for GDPR compliance
});

builder.Services.AddHttpContextAccessor();

// Database Context (InMemory DB for demo)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ClaimsDB"));

var app = builder.Build();

// Seed the database
// Updated to use SeedData.Initialize() which adds the default HR user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    
    // Ensures the DB is created and adds default HR/Lecturer users
    SeedData.Initialize(context); 
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

// 2. Enable Session Middleware (Must be added before MapControllerRoute)
app.UseSession();

// 3. Update Default Route to the Login Page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();