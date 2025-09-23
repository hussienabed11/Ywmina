using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using System.Globalization;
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
    // Â‰« » Õœœ Êﬁ  ’·«ÕÌ… «·ﬂÊﬂÌ
    options.ExpireTimeSpan = TimeSpan.FromDays(7); // √”»Ê⁄

    // ·Ê ⁄«Ê“ «·ﬂÊﬂÌ   Ãœœ ·Ê «·ÌÊ“— ‰‘ÿ
    options.SlidingExpiration = true;

    // «”„ «·ﬂÊﬂÌ («Œ Ì«—Ì)
    options.Cookie.Name = "YwminaAuth";
});


// Services

builder.Services.AddScoped<IHeaderServers, HeaderServers>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAgentService, AgentService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/auth/login";
    options.Cookie.HttpOnly = true;
});


var wwwrootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");

if (!Directory.Exists(wwwrootPath))
{
    Directory.CreateDirectory(wwwrootPath);
}

builder.Services.AddSingleton<IFileProvider>(new PhysicalFileProvider(wwwrootPath));


var app = builder.Build();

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
app.UseStaticFiles();
app.MapStaticAssets();

app.UseSession(); 


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
