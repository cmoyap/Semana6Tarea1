using Microsoft.Extensions.DependencyInjection;
using Productos.Aplicacion.Interfaces;
using Productos.Aplicacion.Servicios;

namespace Productos.Aplicacion;

public static class DependencyInjection
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        servicios.AddScoped<IServicioProductos, ServicioProductos>();
        servicios.AddScoped<IServicioAutenticacion, ServicioAutenticacion>();

        return servicios;
    }
}
