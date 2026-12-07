using Productos.Aplicacion.Dtos.Autenticacion;
using Productos.Aplicacion.Excepciones;
using Productos.Aplicacion.Interfaces;

namespace Productos.Aplicacion.Servicios;

public class ServicioAutenticacion : IServicioAutenticacion
{
    private readonly IRepositorioUsuarios _repositorioUsuarios;
    private readonly IServicioHashContrasena _servicioHash;

    public ServicioAutenticacion(
        IRepositorioUsuarios repositorioUsuarios,
        IServicioHashContrasena servicioHash)
    {
        _repositorioUsuarios = repositorioUsuarios;
        _servicioHash = servicioHash;
    }

    public async Task<UsuarioAutenticado> ValidarCredencialesAsync(
        string nombreUsuario,
        string contrasena,
        CancellationToken cancelacion)
    {
        var usuario = await _repositorioUsuarios.ObtenerPorNombreUsuarioAsync(
            nombreUsuario.Trim(),
            cancelacion);

        if (usuario is null || !usuario.Activo || !_servicioHash.Verificar(contrasena, usuario.ContrasenaHash))
        {
            throw new ExcepcionCredencialesInvalidas("Usuario o contraseña incorrectos.");
        }

        return new UsuarioAutenticado(
            usuario.Id,
            usuario.NombreUsuario,
            usuario.NombreCompleto,
            usuario.Rol);
    }

    public async Task<string> RegistrarInicioSesionAsync(int usuarioId, CancellationToken cancelacion)
    {
        var usuario = await _repositorioUsuarios.ObtenerPorIdAsync(usuarioId, cancelacion);

        if (usuario is null)
        {
            throw new ExcepcionCredencialesInvalidas("Usuario o contraseña incorrectos.");
        }

        var sesionId = Guid.NewGuid().ToString("N");
        usuario.SesionActualId = sesionId;
        usuario.UltimoAcceso = DateTime.UtcNow;
        await _repositorioUsuarios.GuardarCambiosAsync(cancelacion);

        return sesionId;
    }

    public async Task CerrarSesionAsync(int usuarioId, CancellationToken cancelacion)
    {
        var usuario = await _repositorioUsuarios.ObtenerPorIdAsync(usuarioId, cancelacion);

        if (usuario is null)
        {
            return;
        }

        usuario.SesionActualId = null;
        await _repositorioUsuarios.GuardarCambiosAsync(cancelacion);
    }

    public async Task<bool> SesionSigueActivaAsync(
        int usuarioId,
        string sesionId,
        CancellationToken cancelacion)
    {
        var usuario = await _repositorioUsuarios.ObtenerPorIdAsync(usuarioId, cancelacion);

        return usuario is not null
            && usuario.Activo
            && usuario.SesionActualId == sesionId;
    }
}
