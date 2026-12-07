namespace Productos.Aplicacion.Dtos.Productos;

public record RespuestaProducto(
    int Id,
    string Codigo,
    string Nombre,
    string Descripcion,
    decimal Precio,
    int Stock,
    string Categoria,
    bool Activo,
    DateTime FechaCreacion,
    DateTime? FechaActualizacion);
