namespace Productos.Aplicacion.Excepciones;

public class ExcepcionCredencialesInvalidas : Exception
{
    public ExcepcionCredencialesInvalidas(string mensaje)
        : base(mensaje)
    {
    }
}
