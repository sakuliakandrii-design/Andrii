using Andrii.Data;
using Andrii.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;

var builder = WebApplication.CreateBuilder(args);

// --- Додаємо сервіси тут, до Build() ---
builder.Services.AddRazorPages();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AndriiContext") ??
        throw new InvalidOperationException("Connection string 'AndriiContext' not found.")));




// --- Конфігурація pipeline ---

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Doctors", "AdminPolicy"); // обмежимо конкретну папку
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
    {
        policy.RequireRole("Admin");
    });
});
builder.Services.AddAuthentication(options =>
{
    // Вказуємо схему за замовчуванням для SignIn, SignOut і Challenge
    options.DefaultScheme = "Cookies";
    options.DefaultSignInScheme = "Cookies";
    options.DefaultAuthenticateScheme = "Cookies";
    options.DefaultChallengeScheme = "Cookies";
});
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Login";
    });
builder.Services.AddRazorPages();
//builder.Services.AddDefaultIdentity<IdentityUser>(...)
//.AddRoles<IdentityRole>();
//builder.Services.AddDefaultIdentity<IdentityUser>(options =>
//{
//   options.SignIn.RequireConfirmedAccount = false;
//})
//.AddRoles<IdentityRole>()
//.AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
app.Run();
