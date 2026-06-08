using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// 1️⃣ ADD SERVICES
// =====================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// MVC
builder.Services.AddControllersWithViews();

// ================= DATABASE =================
var inMemoryDbName = $"TestDb_{Guid.NewGuid():N}";
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (builder.Environment.IsEnvironment("Testing"))
        options.UseInMemoryDatabase(inMemoryDbName);
    else
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
        );
});

// ================= HTTP CLIENT =================
builder.Services.AddHttpClient();

// ================= CUSTOM SERVICES =================
builder.Services.AddScoped<AttendanceService>();
builder.Services.AddScoped<FaceRecognitionService>();

// ================= HTTP CLIENT (AI SERVER) =================
builder.Services.AddHttpClient<FaceRecognitionService>(client =>
{
    client.BaseAddress = new Uri("http://127.0.0.1:8000");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// ================= SESSION =================
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ================= AUTH =================
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
});

// =====================================================
// 2️⃣ BUILD
// =====================================================

var app = builder.Build();

// =====================================================
// 3️⃣ MIDDLEWARE
// =====================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (!app.Environment.IsEnvironment("Testing"))
    app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// =====================================================
// 4️⃣ ROUTING (🔥 FIX DỨT ĐIỂM Ở ĐÂY)
// =====================================================

// 🔥 ROOT / → HOME PUBLIC
app.MapControllerRoute(
    name: "root",
    pattern: "",
    defaults: new { controller = "Home", action = "Index" }
);

// 🔥 AREA ROUTE (User, Admin...)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);

// 🔥 DEFAULT ROUTE (KHÔNG ÉP VỀ USER NỮA)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);
app.UseSwagger();
app.UseSwaggerUI();
app.Run();
