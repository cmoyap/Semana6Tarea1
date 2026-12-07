namespace Productos.Aplicacion.Interfaces;

public interface IServicioHashContrasena
{
    string Generar(string contrasena);

    bool Verificar(string contrasena, string hash);
}
