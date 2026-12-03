using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;
using SistemaPagoDigital.Services;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SqlServer")
    )
);

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// MVC
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ServicioPagos>();
builder.Services.AddScoped<ServicioRecargas>();
builder.Services.AddScoped<ServicioReportes>();
builder.Services.AddScoped<ServicioCobros>();
builder.Services.AddScoped<ServicioCobros>();
builder.Services.AddHostedService<VencimientoCobros>();

builder.Services.AddRateLimiter(opciones =>
{
    opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opciones.OnRejected = async (rechazo, cancelacion) =>
    {
        var respuesta = rechazo.HttpContext.Response;
        respuesta.ContentType = "text/plain; charset=utf-8";
        await respuesta.WriteAsync(
            "Alcanzaste el límite de consultas. Esperá un minuto y volvé a intentarlo.",
            cancelacion);
    };

    opciones.AddPolicy("ConsultaCobros", contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            contexto.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonimo",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();
app.UseRateLimiter();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


// =====================================
// CREAR ROLES AUTOMÁTICAMENTE
// =====================================

using (var scope = app.Services.CreateScope())
{
    var roleManager =
        scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles =
    {
        Roles.Cliente,
        Roles.Conductor
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(
                new IdentityRole(role)
            );
        }
    }
}

app.Run();
