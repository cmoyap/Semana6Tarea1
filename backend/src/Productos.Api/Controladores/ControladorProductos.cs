using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Productos.Aplicacion.Dtos.Productos;
using Productos.Aplicacion.Interfaces;
using Productos.Dominio.Constantes;

namespace Productos.Api.Controladores;

[ApiController]
[Authorize]
[Route("api/productos")]
public class ControladorProductos : ControllerBase
{
    private readonly IServicioProductos _servicio;

    public ControladorProductos(IServicioProductos servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RespuestaProducto>>> ObtenerTodos(
        CancellationToken cancelacion)
    {
        var productos = await _servicio.ObtenerTodosAsync(cancelacion);
        return Ok(productos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RespuestaProducto>> ObtenerPorId(
        int id,
        CancellationToken cancelacion)
    {
        var producto = await _servicio.ObtenerPorIdAsync(id, cancelacion);
        return Ok(producto);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<ActionResult<RespuestaProducto>> Crear(
        [FromBody] SolicitudCrearProducto solicitud,
        CancellationToken cancelacion)
    {
        var producto = await _servicio.CrearAsync(solicitud, cancelacion);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = producto.Id }, producto);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<ActionResult<RespuestaProducto>> Actualizar(
        int id,
        [FromBody] SolicitudActualizarProducto solicitud,
        CancellationToken cancelacion)
    {
        var producto = await _servicio.ActualizarAsync(id, solicitud, cancelacion);
        return Ok(producto);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancelacion)
    {
        await _servicio.EliminarAsync(id, cancelacion);
        return NoContent();
    }
}
