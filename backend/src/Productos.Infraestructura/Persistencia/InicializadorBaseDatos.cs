using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Productos.Aplicacion.Interfaces;
using Productos.Dominio.Constantes;
using Productos.Dominio.Entidades;

namespace Productos.Infraestructura.Persistencia;

public static class InicializadorBaseDatos
{
    public static async Task SembrarAsync(
        ContextoProductos contexto,
        IServicioHashContrasena servicioHash,
        IConfiguration configuracion,
        ILogger registro,
        CancellationToken cancelacion)
    {
        await CrearUsuarioAsync(
            contexto,
            servicioHash,
            configuracion,
            registro,
            Roles.Administrador,
            "Administrador",
            cancelacion);

        await CrearUsuarioAsync(
            contexto,
            servicioHash,
            configuracion,
            registro,
            Roles.Consulta,
            "Usuario de consulta",
            cancelacion);

        await contexto.SaveChangesAsync(cancelacion);
    }

    private static async Task CrearUsuarioAsync(
        ContextoProductos contexto,
        IServicioHashContrasena servicioHash,
        IConfiguration configuracion,
        ILogger registro,
        string rol,
        string nombreCompletoPredeterminado,
        CancellationToken cancelacion)
    {
        var nombreUsuario = configuracion[$"Semilla:{rol}:NombreUsuario"];
        var contrasena = configuracion[$"Semilla:{rol}:Contrasena"];
        var nombreCompleto = configuracion[$"Semilla:{rol}:NombreCompleto"]
            ?? nombreCompletoPredeterminado;

        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contrasena))
        {
            registro.LogWarning(
                "No se creó el usuario {Rol}: falta configurar su nombre de usuario o su contraseña.",
                rol);
            return;
        }

        var existe = await contexto.Usuarios
            .AnyAsync(usuario => usuario.NombreUsuario == nombreUsuario, cancelacion);

        if (existe)
        {
            return;
        }

        contexto.Usuarios.Add(new Usuario
        {
            NombreUsuario = nombreUsuario.Trim(),
            NombreCompleto = nombreCompleto.Trim(),
            ContrasenaHash = servicioHash.Generar(contrasena),
            Rol = rol,
            Activo = true
        });
    }
}
