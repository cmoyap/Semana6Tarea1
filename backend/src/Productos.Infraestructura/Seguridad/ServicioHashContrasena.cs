using Productos.Aplicacion.Interfaces;

namespace Productos.Infraestructura.Seguridad;

public class ServicioHashContrasena : IServicioHashContrasena
{
    private const int FactorTrabajo = 12;

    public string Generar(string contrasena)
    {
        return BCrypt.Net.BCrypt.HashPassword(contrasena, FactorTrabajo);
    }

    public bool Verificar(string contrasena, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(contrasena, hash);
        }
        catch
        {
            return false;
        }
    }
}
