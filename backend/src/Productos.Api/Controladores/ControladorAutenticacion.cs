using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Productos.Aplicacion.Dtos.Autenticacion;
using Productos.Aplicacion.Interfaces;

namespace Productos.Api.Controladores;

[ApiController]
[Route("api/autenticacion")]
public class ControladorAutenticacion : ControllerBase
{
    private readonly IServicioAutenticacion _servicio;
    private readonly IAntiforgery _antiforgery;

    public ControladorAutenticacion(
        IServicioAutenticacion servicio,
        IAntiforgery antiforgery)
    {
        _servicio = servicio;
        _antiforgery = antiforgery;
    }

    [HttpGet("csrf")]
    [AllowAnonymous]
    public ActionResult<RespuestaTokenCsrf> ObtenerTokenCsrf()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new RespuestaTokenCsrf(tokens.RequestToken!));
    }

    [HttpPost("iniciar-sesion")]
    [AllowAnonymous]
    [EnableRateLimiting("inicio-sesion")]
    public async Task<ActionResult<RespuestaSesion>> IniciarSesion(
        [FromBody] SolicitudInicioSesion solicitud,
        CancellationToken cancelacion)
    {
        var usuario = await _servicio.ValidarCredencialesAsync(
            solicitud.NombreUsuario,
            solicitud.Contrasena,
            cancelacion);

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        var sesionId = await _servicio.RegistrarInicioSesionAsync(usuario.Id, cancelacion);

        var identidad = new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim(ClaimTypes.GivenName, usuario.NombreCompleto),
                new Claim(ClaimTypes.Role, usuario.Rol),
                new Claim("sesion", sesionId)
            },
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identidad);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = false });

        HttpContext.User = principal;

        var tokenCsrf = _antiforgery.GetAndStoreTokens(HttpContext).RequestToken!;

        return Ok(new RespuestaSesion(
            usuario.Id,
            usuario.NombreUsuario,
            usuario.NombreCompleto,
            usuario.Rol,
            tokenCsrf));
    }

    [HttpGet("sesion")]
    [Authorize]
    public ActionResult<RespuestaSesion> ObtenerSesion()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var nombreUsuario = User.FindFirstValue(ClaimTypes.Name)!;
        var nombreCompleto = User.FindFirstValue(ClaimTypes.GivenName)!;
        var rol = User.FindFirstValue(ClaimTypes.Role)!;
        var tokenCsrf = _antiforgery.GetAndStoreTokens(HttpContext).RequestToken!;

        return Ok(new RespuestaSesion(id, nombreUsuario, nombreCompleto, rol, tokenCsrf));
    }

    [HttpPost("cerrar-sesion")]
    [Authorize]
    public async Task<IActionResult> CerrarSesion(CancellationToken cancelacion)
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await _servicio.CerrarSesionAsync(id, cancelacion);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        Response.Cookies.Delete("xsrf-productos");

        return NoContent();
    }
}
