namespace Productos.Dominio.Entidades;

public class Usuario
{
    public int Id { get; set; }

    public string NombreUsuario { get; set; } = string.Empty;

    public string NombreCompleto { get; set; } = string.Empty;

    public string ContrasenaHash { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public string? SesionActualId { get; set; }

    public DateTime? UltimoAcceso { get; set; }
}
