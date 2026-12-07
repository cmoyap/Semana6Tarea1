using Productos.Dominio.Entidades;

namespace Productos.Aplicacion.Interfaces;

public interface IRepositorioProductos
{
    Task<IReadOnlyList<Producto>> ObtenerTodosAsync(CancellationToken cancelacion);

    Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken cancelacion);

    Task<bool> ExisteCodigoAsync(string codigo, int? idExcluido, CancellationToken cancelacion);

    Task AgregarAsync(Producto producto, CancellationToken cancelacion);

    Task ActualizarAsync(Producto producto, CancellationToken cancelacion);

    Task EliminarAsync(Producto producto, CancellationToken cancelacion);
}
