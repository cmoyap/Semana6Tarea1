using Microsoft.AspNetCore.Mvc;
using Productos.Infraestructura.Persistencia;

namespace Productos.Api.Controladores;

[ApiController]
[Route("api/salud")]
public class ControladorSalud : ControllerBase
{
    private readonly ContextoProductos _contexto;

    public ControladorSalud(ContextoProductos contexto)
    {
        _contexto = contexto;
    }

    [HttpGet]
    public async Task<IActionResult> Obtener(CancellationToken cancelacion)
    {
        var conectada = await _contexto.Database.CanConnectAsync(cancelacion);

        if (!conectada)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new { estado = "degradado", baseDatos = "sin conexion" });
        }

        return Ok(new { estado = "saludable", baseDatos = "conectada" });
    }
}
