/* Autor: Edgardo Cardona
   Empresa: Unimex
   Fecha: 24-07-26
   Marca Cambio: Edgardo Cardona 24-07-26
                 Javier Garcia 24-07-26
                 Owen Rios 24-07-26
                 Gerardo Leon 24-07-26
                 Oscar Jimenez 22-07-26*/

                 
using LoginMvcMariaDb.Data;
using LoginMvcMariaDb.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();

builder.Services.AddSingleton<MariaDbConnectionFactory>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IChoferService, ChoferService>();
builder.Services.AddScoped<IAlumnoService, AlumnoService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();