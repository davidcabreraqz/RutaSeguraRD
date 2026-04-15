using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaSeguraRD.Data;
using RutaSeguraRD.Models;
using RutaSeguraRD.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId =
            builder.Configuration["Authentication:Google:ClientId"]
            ?? Environment.GetEnvironmentVariable("Authentication__Google__ClientId")
            ?? string.Empty;

        options.ClientSecret =
            builder.Configuration["Authentication:Google:ClientSecret"]
            ?? Environment.GetEnvironmentVariable("Authentication__Google__ClientSecret")
            ?? string.Empty;

        options.Events.OnRemoteFailure = context =>
        {
            context.Response.Redirect("/Identity/Account/Login?authError=google_cancelled");
            context.HandleResponse();
            return Task.CompletedTask;
        };
    });

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddRazorPages();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddHttpClient();
builder.Services.AddScoped<GeminiRouteAssistantService>();
builder.Services.AddScoped<RecaptchaVerificationService>();

var app = builder.Build();

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    if (!db.SafetyTips.Any())
    {
        db.SafetyTips.AddRange(
            new SafetyTip
            {
                Title = "Cruza por zonas visibles",
                Category = "Peatón",
                Content = "Cruza la calle por pasos visibles y evita hacerlo entre vehículos o en zonas oscuras."
            },
            new SafetyTip
            {
                Title = "Verifica la placa antes de abordar",
                Category = "Pasajero",
                Content = "Antes de subir a un taxi o vehículo por app, confirma placa, conductor y ruta."
            },
            new SafetyTip
            {
                Title = "Usa casco correctamente",
                Category = "Motociclista",
                Content = "El casco debe ir bien ajustado y abrochado para protegerte de manera efectiva."
            },
            new SafetyTip
            {
                Title = "Respeta los límites de velocidad",
                Category = "Conductor",
                Content = "Reducir la velocidad disminuye la probabilidad y gravedad de los accidentes."
            },
            new SafetyTip
            {
                Title = "Evita distracciones al caminar",
                Category = "Peatón",
                Content = "No cruces mirando el celular. Mantente atento al tránsito y al entorno."
            },
            new SafetyTip
            {
                Title = "Usa cinturón de seguridad",
                Category = "Pasajero",
                Content = "Aunque viajes en trayectos cortos, el cinturón puede marcar la diferencia."
            }
        );

        db.SaveChanges();
    }
}

app.Run();
