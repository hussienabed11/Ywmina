using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Ywmina.App;
using Ywmina.App.Seeds;
using Ywmina.Core.Interface;
using Ywmina.Core.Mapper;
using Ywmina.Core.Services;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.Entites;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("YwminaDB")));


builder.Services.AddIdentity<AppUser, AppRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAutoMapper(x => x.AddProfile(new DomainProfile()));

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSingleton<JsonLocalizationService>();
builder.Services.AddControllersWithViews();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    // هنا بتحدد وقت صلاحية الكوكي
    options.ExpireTimeSpan = TimeSpan.FromDays(7); // أسبوع

    // لو عاوز الكوكي تتجدد لو اليوزر نشط
    options.SlidingExpiration = true;

    // اسم الكوكي (اختياري)
    options.Cookie.Name = "YwminaAuth";
});


// Services

builder.Services.AddScoped<IHeaderServers, HeaderServers>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAgentService, AgentService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IGoogleMeetService, GoogleMeetService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddHttpClient(); // مهم لـ IHttpClientFactory


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/auth/login";
    options.Cookie.HttpOnly = true;
});
// Program.cs

builder.Services.AddAuthentication().AddGoogle(options =>
{
    IConfigurationSection googleAuthSection = builder.Configuration.GetSection("GoogleAuth");

    options.ClientId = googleAuthSection["ClientId"];
    options.ClientSecret = googleAuthSection["ClientSecret"];
});

// ... إعدادات قاعدة البيانات وغيرها

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/auth/Login";
    options.LogoutPath = "/auth/Logout";
});

var wwwrootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");

if (!Directory.Exists(wwwrootPath))
{
    Directory.CreateDirectory(wwwrootPath);
}

builder.Services.AddSingleton<IFileProvider>(new PhysicalFileProvider(wwwrootPath));

builder.WebHost.ConfigureKestrel(options =>
{
    // تحديد الحد الأقصى لعدد الاتصالات المتزامنة (Connections)
    options.Limits.MaxConcurrentConnections = 1000;

    // تحديد الحد الأقصى لعدد الطلبات المتزامنة لكل اتصال
    options.Limits.MaxConcurrentUpgradedConnections = 1000;

    // (اختياري) تحديد حجم الطلب الأقصى (مثلاً 50 ميجابايت)
    options.Limits.MaxRequestBodySize = 50 * 1024 * 1024; // 50 MB
});

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 300; // عدد الطلبات
        opt.Window = TimeSpan.FromMinutes(1); // في الدقيقة الواحدة
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 10;
    });
});

var app = builder.Build();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        if (ctx.File.Name.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.ContentType = "audio/wav";
        }
    }
});


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedRoles.SeedRolesAsync(services);
}
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbUserSeeder.SeedAdminAsync(services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();

app.UseSession();
app.UseStaticFiles(); // لو مش موجود
app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "application/octet-stream",
    OnPrepareResponse = ctx =>
    {
        // إجبار Content-Length + السماح بالـ Range requests
        ctx.Context.Response.Headers["Accept-Ranges"] = "bytes";
    }
});
app.UseRateLimiter();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");


app.Run();
