namespace Productos.Aplicacion.Dtos.Autenticacion;

public record UsuarioAutenticado(
    int Id,
    string NombreUsuario,
    string NombreCompleto,
    string Rol);
