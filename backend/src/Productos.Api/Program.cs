using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Productos.Api.Manejadores;
using Productos.Api.Middleware;
using Productos.Aplicacion;
using Productos.Aplicacion.Interfaces;
using Productos.Infraestructura;
using Productos.Infraestructura.Persistencia;

var builder = WebApplication.CreateBuilder(args);

var esDesarrollo = builder.Environment.IsDevelopment();
var politicaCookieSegura = esDesarrollo ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;

builder.Services.AgregarInfraestructura(builder.Configuration);
builder.Services.AgregarAplicacion();

builder.Services.AddAntiforgery(opciones =>
{
    opciones.HeaderName = "X-XSRF-TOKEN";
    opciones.Cookie.Name = "xsrf-productos";
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.SecurePolicy = politicaCookieSegura;
    opciones.Cookie.SameSite = SameSiteMode.Strict;
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.Cookie.Name = "sesion-productos";
        opciones.Cookie.HttpOnly = true;
        opciones.Cookie.SecurePolicy = politicaCookieSegura;
        opciones.Cookie.SameSite = SameSiteMode.Lax;
        opciones.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        opciones.SlidingExpiration = true;

        opciones.Events.OnRedirectToLogin = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };

        opciones.Events.OnRedirectToAccessDenied = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };

        opciones.Events.OnValidatePrincipal = async contexto =>
        {
            var idTexto = contexto.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var sesionId = contexto.Principal?.FindFirstValue("sesion");

            if (!int.TryParse(idTexto, out var usuarioId) || string.IsNullOrWhiteSpace(sesionId))
            {
                contexto.RejectPrincipal();
                await contexto.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);
                return;
            }

            var servicio = contexto.HttpContext.RequestServices
                .GetRequiredService<IServicioAutenticacion>();

            var sesionActiva = await servicio.SesionSigueActivaAsync(
                usuarioId,
                sesionId,
                contexto.HttpContext.RequestAborted);

            if (!sesionActiva)
            {
                contexto.RejectPrincipal();
                await contexto.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(opciones =>
{
    opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opciones.AddFixedWindowLimiter("inicio-sesion", ventana =>
    {
        ventana.PermitLimit = 5;
        ventana.Window = TimeSpan.FromMinutes(1);
        ventana.QueueLimit = 0;
    });
});

builder.Services.AddControllers();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorExcepciones>();
builder.Services.AddOpenApi();

builder.Services.Configure<ApiBehaviorOptions>(opciones =>
{
    opciones.InvalidModelStateResponseFactory = contexto =>
    {
        var errores = contexto.ModelState
            .Where(entrada => entrada.Value?.Errors.Count > 0)
            .ToDictionary(
                entrada => entrada.Key,
                entrada => entrada.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "Valor inválido."
                        : error.ErrorMessage)
                    .ToArray());

        var respuesta = new ValidationProblemDetails(errores)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Datos inválidos",
            Detail = "Revisa los campos enviados."
        };

        return new BadRequestObjectResult(respuesta);
    };
});

var app = builder.Build();

if (!EF.IsDesignTime)
{
    using var alcance = app.Services.CreateScope();
    var proveedor = alcance.ServiceProvider;
    var contexto = proveedor.GetRequiredService<ContextoProductos>();
    var servicioHash = proveedor.GetRequiredService<IServicioHashContrasena>();
    var registro = proveedor.GetRequiredService<ILoggerFactory>().CreateLogger("Semilla");

    await InicializadorBaseDatos.SembrarAsync(
        contexto,
        servicioHash,
        app.Configuration,
        registro,
        CancellationToken.None);
}

app.UseExceptionHandler();
app.UseMiddleware<MiddlewareAntiforgery>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
