using Productos.Aplicacion.Interfaces;

namespace Productos.Pruebas.Dobles;

public class ServicioHashContrasenaFalso : IServicioHashContrasena
{
    public string Generar(string contrasena)
    {
        return $"hash:{contrasena}";
    }

    public bool Verificar(string contrasena, string hash)
    {
        return hash == $"hash:{contrasena}";
    }
}
