using Productos.Aplicacion.Dtos.Productos;
using Productos.Aplicacion.Excepciones;
using Productos.Aplicacion.Interfaces;
using Productos.Dominio.Entidades;

namespace Productos.Aplicacion.Servicios;

public class ServicioProductos : IServicioProductos
{
    private readonly IRepositorioProductos _repositorio;

    public ServicioProductos(IRepositorioProductos repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IReadOnlyList<RespuestaProducto>> ObtenerTodosAsync(CancellationToken cancelacion)
    {
        var productos = await _repositorio.ObtenerTodosAsync(cancelacion);
        return productos.Select(Mapear).ToList();
    }

    public async Task<RespuestaProducto> ObtenerPorIdAsync(int id, CancellationToken cancelacion)
    {
        var producto = await _repositorio.ObtenerPorIdAsync(id, cancelacion);

        if (producto is null)
        {
            throw new ExcepcionNoEncontrado($"No existe el producto con id {id}.");
        }

        return Mapear(producto);
    }

    public async Task<RespuestaProducto> CrearAsync(
        SolicitudCrearProducto solicitud,
        CancellationToken cancelacion)
    {
        var codigo = NormalizarCodigo(solicitud.Codigo);

        if (await _repositorio.ExisteCodigoAsync(codigo, null, cancelacion))
        {
            throw new ExcepcionValidacion($"Ya existe un producto con el código {codigo}.");
        }

        var producto = new Producto
        {
            Codigo = codigo,
            Nombre = solicitud.Nombre.Trim(),
            Descripcion = solicitud.Descripcion.Trim(),
            Precio = solicitud.Precio,
            Stock = solicitud.Stock,
            Categoria = solicitud.Categoria.Trim(),
            Activo = solicitud.Activo,
            FechaCreacion = DateTime.UtcNow
        };

        await _repositorio.AgregarAsync(producto, cancelacion);

        return Mapear(producto);
    }

    public async Task<RespuestaProducto> ActualizarAsync(
        int id,
        SolicitudActualizarProducto solicitud,
        CancellationToken cancelacion)
    {
        var producto = await _repositorio.ObtenerPorIdAsync(id, cancelacion);

        if (producto is null)
        {
            throw new ExcepcionNoEncontrado($"No existe el producto con id {id}.");
        }

        var codigo = NormalizarCodigo(solicitud.Codigo);

        if (await _repositorio.ExisteCodigoAsync(codigo, id, cancelacion))
        {
            throw new ExcepcionValidacion($"Ya existe un producto con el código {codigo}.");
        }

        producto.Codigo = codigo;
        producto.Nombre = solicitud.Nombre.Trim();
        producto.Descripcion = solicitud.Descripcion.Trim();
        producto.Precio = solicitud.Precio;
        producto.Stock = solicitud.Stock;
        producto.Categoria = solicitud.Categoria.Trim();
        producto.Activo = solicitud.Activo;
        producto.FechaActualizacion = DateTime.UtcNow;

        await _repositorio.ActualizarAsync(producto, cancelacion);

        return Mapear(producto);
    }

    public async Task EliminarAsync(int id, CancellationToken cancelacion)
    {
        var producto = await _repositorio.ObtenerPorIdAsync(id, cancelacion);

        if (producto is null)
        {
            throw new ExcepcionNoEncontrado($"No existe el producto con id {id}.");
        }

        await _repositorio.EliminarAsync(producto, cancelacion);
    }

    private static string NormalizarCodigo(string codigo)
    {
        return codigo.Trim().ToUpperInvariant();
    }

    private static RespuestaProducto Mapear(Producto producto)
    {
        return new RespuestaProducto(
            producto.Id,
            producto.Codigo,
            producto.Nombre,
            producto.Descripcion,
            producto.Precio,
            producto.Stock,
            producto.Categoria,
            producto.Activo,
            producto.FechaCreacion,
            producto.FechaActualizacion);
    }
}
