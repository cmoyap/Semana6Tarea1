using Productos.Aplicacion.Excepciones;
using Productos.Aplicacion.Servicios;
using Productos.Dominio.Constantes;
using Productos.Dominio.Entidades;
using Productos.Infraestructura.Persistencia.Repositorios;
using Productos.Pruebas.Dobles;
using Productos.Pruebas.Utilidades;

namespace Productos.Pruebas.Servicios;

public class ServicioAutenticacionPruebas
{
    private static async Task<(ServicioAutenticacion Servicio, Usuario Usuario)> PrepararAsync(
        bool activo = true)
    {
        var contexto = FabricaContexto.Crear();
        var hash = new ServicioHashContrasenaFalso();

        var usuario = new Usuario
        {
            NombreUsuario = "admin",
            NombreCompleto = "Administrador",
            ContrasenaHash = hash.Generar("Admin123!"),
            Rol = Roles.Administrador,
            Activo = activo
        };

        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();

        var servicio = new ServicioAutenticacion(new RepositorioUsuarios(contexto), hash);
        return (servicio, usuario);
    }

    [Fact]
    public async Task Validar_credenciales_validas_devuelve_el_usuario()
    {
        var (servicio, _) = await PrepararAsync();

        var usuario = await servicio.ValidarCredencialesAsync(
            " admin ",
            "Admin123!",
            CancellationToken.None);

        Assert.Equal("admin", usuario.NombreUsuario);
        Assert.Equal(Roles.Administrador, usuario.Rol);
    }

    [Fact]
    public async Task Validar_contrasena_incorrecta_lanza_excepcion()
    {
        var (servicio, _) = await PrepararAsync();

        await Assert.ThrowsAsync<ExcepcionCredencialesInvalidas>(
            () => servicio.ValidarCredencialesAsync("admin", "Incorrecta1!", CancellationToken.None));
    }

    [Fact]
    public async Task Validar_usuario_inactivo_lanza_excepcion()
    {
        var (servicio, _) = await PrepararAsync(activo: false);

        await Assert.ThrowsAsync<ExcepcionCredencialesInvalidas>(
            () => servicio.ValidarCredencialesAsync("admin", "Admin123!", CancellationToken.None));
    }

    [Fact]
    public async Task Registrar_sesion_genera_id_y_actualiza_el_acceso()
    {
        var (servicio, usuario) = await PrepararAsync();

        var sesionId = await servicio.RegistrarInicioSesionAsync(usuario.Id, CancellationToken.None);

        Assert.False(string.IsNullOrWhiteSpace(sesionId));
        Assert.True(await servicio.SesionSigueActivaAsync(usuario.Id, sesionId, CancellationToken.None));
    }

    [Fact]
    public async Task Cerrar_sesion_invalida_el_id_anterior()
    {
        var (servicio, usuario) = await PrepararAsync();
        var sesionId = await servicio.RegistrarInicioSesionAsync(usuario.Id, CancellationToken.None);

        await servicio.CerrarSesionAsync(usuario.Id, CancellationToken.None);

        Assert.False(await servicio.SesionSigueActivaAsync(usuario.Id, sesionId, CancellationToken.None));
    }
}
