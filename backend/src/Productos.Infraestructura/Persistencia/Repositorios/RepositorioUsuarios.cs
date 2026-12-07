using Microsoft.EntityFrameworkCore;
using Productos.Aplicacion.Interfaces;
using Productos.Dominio.Entidades;

namespace Productos.Infraestructura.Persistencia.Repositorios;

public class RepositorioUsuarios : IRepositorioUsuarios
{
    private readonly ContextoProductos _contexto;

    public RepositorioUsuarios(ContextoProductos contexto)
    {
        _contexto = contexto;
    }

    public async Task<Usuario?> ObtenerPorNombreUsuarioAsync(
        string nombreUsuario,
        CancellationToken cancelacion)
    {
        return await _contexto.Usuarios
            .FirstOrDefaultAsync(usuario => usuario.NombreUsuario == nombreUsuario, cancelacion);
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken cancelacion)
    {
        return await _contexto.Usuarios
            .FirstOrDefaultAsync(usuario => usuario.Id == id, cancelacion);
    }

    public async Task GuardarCambiosAsync(CancellationToken cancelacion)
    {
        await _contexto.SaveChangesAsync(cancelacion);
    }
}
