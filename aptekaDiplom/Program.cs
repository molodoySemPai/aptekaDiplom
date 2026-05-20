using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using aptekaDiplom.Data;
using aptekaDiplom.Models;
using aptekaDiplom.Services;
using aptekaDiplom.Components;
using Microsoft.AspNetCore.Antiforgery;

var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Подключение PostgreSQL
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseLazyLoadingProxies());

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Добавьте свои сервисы
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<OrderService>();

// Настройка аутентификации
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

//ДОБАВЬТЕ ЭТУ СТРОКУ
app.UseAntiforgery();

//ЭТО ВАЖНО ДЛЯ BLAZOR
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();