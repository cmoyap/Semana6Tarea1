using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Productos.Aplicacion.Interfaces;
using Productos.Infraestructura.Persistencia;
using Productos.Infraestructura.Persistencia.Repositorios;
using Productos.Infraestructura.Seguridad;

namespace Productos.Infraestructura;

public static class DependencyInjection
{
    public static IServiceCollection AgregarInfraestructura(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        var cadenaConexion = configuracion["CadenasConexion:Productos"];

        if (string.IsNullOrWhiteSpace(cadenaConexion))
        {
            throw new InvalidOperationException(
                "Falta configurar la cadena de conexión CadenasConexion:Productos.");
        }

        servicios.AddDbContext<ContextoProductos>(opciones => opciones.UseNpgsql(cadenaConexion));
        servicios.AddScoped<IRepositorioProductos, RepositorioProductos>();
        servicios.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
        servicios.AddSingleton<IServicioHashContrasena, ServicioHashContrasena>();

        return servicios;
    }
}
