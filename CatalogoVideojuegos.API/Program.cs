using CatalogoVideojuegos.API.Data;
using CatalogoVideojuegos.API.Middleware;
using CatalogoVideojuegos.API.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Controladores de la API
builder.Services.AddControllers();

// Autenticación con cookie: la API responde 401 en vez de redirigir
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.Cookie.Name = "CatalogoVideojuegos.Sesion";
        opciones.Cookie.HttpOnly = true;
        opciones.ExpireTimeSpan = TimeSpan.FromHours(2);
        opciones.Events.OnRedirectToLogin = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    });

// Todos los endpoints requieren sesión, salvo los marcados con [AllowAnonymous]
builder.Services.AddAuthorization(opciones =>
{
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Repositorio genérico (persistencia en archivos JSON)
builder.Services.AddSingleton(typeof(IRepositorio<>), typeof(RepositorioJson<>));

// Servicios de cada módulo
// (cada rama feature/ registra aquí su servicio)
builder.Services.AddScoped<IDesarrolladoraService, DesarrolladoraService>();
builder.Services.AddScoped<IPlataformaService, PlataformaService>();
builder.Services.AddScoped<IVideojuegoService, VideojuegoService>();
builder.Services.AddScoped<IResenaService, ResenaService>();

var app = builder.Build();

app.UseMiddleware<ManejoErroresMiddleware>();

// Interfaz web ubicada en wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
