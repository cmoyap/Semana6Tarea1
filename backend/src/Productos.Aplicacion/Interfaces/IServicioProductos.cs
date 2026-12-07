using Productos.Aplicacion.Dtos.Productos;

namespace Productos.Aplicacion.Interfaces;

public interface IServicioProductos
{
    Task<IReadOnlyList<RespuestaProducto>> ObtenerTodosAsync(CancellationToken cancelacion);

    Task<RespuestaProducto> ObtenerPorIdAsync(int id, CancellationToken cancelacion);

    Task<RespuestaProducto> CrearAsync(SolicitudCrearProducto solicitud, CancellationToken cancelacion);

    Task<RespuestaProducto> ActualizarAsync(
        int id,
        SolicitudActualizarProducto solicitud,
        CancellationToken cancelacion);

    Task EliminarAsync(int id, CancellationToken cancelacion);
}
