namespace Productos.Aplicacion.Dtos.Autenticacion;

public record RespuestaSesion(
    int Id,
    string NombreUsuario,
    string NombreCompleto,
    string Rol,
    string TokenCsrf);
