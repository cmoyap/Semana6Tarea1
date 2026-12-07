using Microsoft.EntityFrameworkCore;
using Productos.Aplicacion.Interfaces;
using Productos.Dominio.Entidades;

namespace Productos.Infraestructura.Persistencia.Repositorios;

public class RepositorioProductos : IRepositorioProductos
{
    private readonly ContextoProductos _contexto;

    public RepositorioProductos(ContextoProductos contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Producto>> ObtenerTodosAsync(CancellationToken cancelacion)
    {
        return await _contexto.Productos
            .AsNoTracking()
            .OrderBy(producto => producto.Nombre)
            .ToListAsync(cancelacion);
    }

    public async Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken cancelacion)
    {
        return await _contexto.Productos
            .FirstOrDefaultAsync(producto => producto.Id == id, cancelacion);
    }

    public async Task<bool> ExisteCodigoAsync(
        string codigo,
        int? idExcluido,
        CancellationToken cancelacion)
    {
        var consulta = _contexto.Productos
            .AsNoTracking()
            .Where(producto => producto.Codigo == codigo);

        if (idExcluido.HasValue)
        {
            consulta = consulta.Where(producto => producto.Id != idExcluido.Value);
        }

        return await consulta.AnyAsync(cancelacion);
    }

    public async Task AgregarAsync(Producto producto, CancellationToken cancelacion)
    {
        await _contexto.Productos.AddAsync(producto, cancelacion);
        await _contexto.SaveChangesAsync(cancelacion);
    }

    public async Task ActualizarAsync(Producto producto, CancellationToken cancelacion)
    {
        _contexto.Productos.Update(producto);
        await _contexto.SaveChangesAsync(cancelacion);
    }

    public async Task EliminarAsync(Producto producto, CancellationToken cancelacion)
    {
        _contexto.Productos.Remove(producto);
        await _contexto.SaveChangesAsync(cancelacion);
    }
}
