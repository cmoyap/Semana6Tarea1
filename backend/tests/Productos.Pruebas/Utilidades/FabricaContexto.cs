using Microsoft.EntityFrameworkCore;
using Productos.Infraestructura.Persistencia;

namespace Productos.Pruebas.Utilidades;

public static class FabricaContexto
{
    public static ContextoProductos Crear()
    {
        var opciones = new DbContextOptionsBuilder<ContextoProductos>()
            .UseInMemoryDatabase($"productos-pruebas-{Guid.NewGuid():N}")
            .Options;

        return new ContextoProductos(opciones);
    }
}
