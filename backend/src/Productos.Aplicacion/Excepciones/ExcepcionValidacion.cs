namespace Productos.Aplicacion.Excepciones;

public class ExcepcionValidacion : Exception
{
    public ExcepcionValidacion(string mensaje)
        : base(mensaje)
    {
    }
}
