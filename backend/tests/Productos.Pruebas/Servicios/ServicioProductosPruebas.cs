using Productos.Aplicacion.Dtos.Productos;
using Productos.Aplicacion.Excepciones;
using Productos.Aplicacion.Servicios;
using Productos.Infraestructura.Persistencia.Repositorios;
using Productos.Pruebas.Utilidades;

namespace Productos.Pruebas.Servicios;

public class ServicioProductosPruebas
{
    private static SolicitudCrearProducto CrearSolicitud(string codigo = "P-001", string nombre = "Cemento")
    {
        return new SolicitudCrearProducto
        {
            Codigo = codigo,
            Nombre = $" {nombre} ",
            Descripcion = " Saco de 50 kg ",
            Precio = 12.5m,
            Stock = 10,
            Categoria = " Materiales ",
            Activo = true
        };
    }

    private static SolicitudActualizarProducto CrearSolicitudActualizacion()
    {
        return new SolicitudActualizarProducto
        {
            Codigo = "P-001",
            Nombre = "Cemento gris",
            Descripcion = "Saco de 50 kg",
            Precio = 13m,
            Stock = 25,
            Categoria = "Materiales",
            Activo = false
        };
    }

    [Fact]
    public async Task Crear_guarda_el_producto_normalizado()
    {
        await using var contexto = FabricaContexto.Crear();
        var servicio = new ServicioProductos(new RepositorioProductos(contexto));

        var respuesta = await servicio.CrearAsync(CrearSolicitud(), CancellationToken.None);

        Assert.Equal("P-001", respuesta.Codigo);
        Assert.Equal("Cemento", respuesta.Nombre);
        Assert.Equal("Saco de 50 kg", respuesta.Descripcion);
        Assert.Equal("Materiales", respuesta.Categoria);
        Assert.Single(contexto.Productos);
    }

    [Fact]
    public async Task Crear_con_codigo_duplicado_lanza_excepcion()
    {
        await using var contexto = FabricaContexto.Crear();
        var servicio = new ServicioProductos(new RepositorioProductos(contexto));

        await servicio.CrearAsync(CrearSolicitud(), CancellationToken.None);

        await Assert.ThrowsAsync<ExcepcionValidacion>(
            () => servicio.CrearAsync(CrearSolicitud(" p-001 "), CancellationToken.None));
    }

    [Fact]
    public async Task ObtenerTodos_devuelve_los_productos()
    {
        await using var contexto = FabricaContexto.Crear();
        var servicio = new ServicioProductos(new RepositorioProductos(contexto));

        await servicio.CrearAsync(CrearSolicitud("P-002", "Arena"), CancellationToken.None);
        await servicio.CrearAsync(CrearSolicitud("P-001", "Cemento"), CancellationToken.None);

        var productos = await servicio.ObtenerTodosAsync(CancellationToken.None);

        Assert.Equal(2, productos.Count);
        Assert.Equal("P-002", productos[0].Codigo);
    }

    [Fact]
    public async Task ObtenerPorId_inexistente_lanza_excepcion()
    {
        await using var contexto = FabricaContexto.Crear();
        var servicio = new ServicioProductos(new RepositorioProductos(contexto));

        await Assert.ThrowsAsync<ExcepcionNoEncontrado>(
            () => servicio.ObtenerPorIdAsync(999, CancellationToken.None));
    }

    [Fact]
    public async Task Actualizar_modifica_los_datos()
    {
        await using var contexto = FabricaContexto.Crear();
        var servicio = new ServicioProductos(new RepositorioProductos(contexto));
        var creado = await servicio.CrearAsync(CrearSolicitud(), CancellationToken.None);

        var actualizado = await servicio.ActualizarAsync(
            creado.Id,
            CrearSolicitudActualizacion(),
            CancellationToken.None);

        Assert.Equal("Cemento gris", actualizado.Nombre);
        Assert.Equal(13m, actualizado.Precio);
        Assert.Equal(25, actualizado.Stock);
        Assert.False(actualizado.Activo);
        Assert.NotNull(actualizado.FechaActualizacion);
    }

    [Fact]
    public async Task Eliminar_quita_el_producto()
    {
        await using var contexto = FabricaContexto.Crear();
        var servicio = new ServicioProductos(new RepositorioProductos(contexto));
        var creado = await servicio.CrearAsync(CrearSolicitud(), CancellationToken.None);

        await servicio.EliminarAsync(creado.Id, CancellationToken.None);

        Assert.Empty(contexto.Productos);
    }
}
