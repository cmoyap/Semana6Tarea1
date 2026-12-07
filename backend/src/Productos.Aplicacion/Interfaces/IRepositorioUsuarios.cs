using Productos.Dominio.Entidades;

namespace Productos.Aplicacion.Interfaces;

public interface IRepositorioUsuarios
{
    Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken cancelacion);

    Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken cancelacion);

    Task GuardarCambiosAsync(CancellationToken cancelacion);
}
