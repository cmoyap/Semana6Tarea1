using Productos.Aplicacion.Dtos.Autenticacion;

namespace Productos.Aplicacion.Interfaces;

public interface IServicioAutenticacion
{
    Task<UsuarioAutenticado> ValidarCredencialesAsync(
        string nombreUsuario,
        string contrasena,
        CancellationToken cancelacion);

    Task<string> RegistrarInicioSesionAsync(int usuarioId, CancellationToken cancelacion);

    Task CerrarSesionAsync(int usuarioId, CancellationToken cancelacion);

    Task<bool> SesionSigueActivaAsync(int usuarioId, string sesionId, CancellationToken cancelacion);
}
