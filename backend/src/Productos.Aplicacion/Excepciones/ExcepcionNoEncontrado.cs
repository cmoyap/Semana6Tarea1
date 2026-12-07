namespace Productos.Aplicacion.Excepciones;

public class ExcepcionNoEncontrado : Exception
{
    public ExcepcionNoEncontrado(string mensaje)
        : base(mensaje)
    {
    }
}
