using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Productos.Aplicacion.Excepciones;

namespace Productos.Api.Manejadores;

public class ManejadorExcepciones : IExceptionHandler
{
    private readonly ILogger<ManejadorExcepciones> _registro;

    public ManejadorExcepciones(ILogger<ManejadorExcepciones> registro)
    {
        _registro = registro;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext contexto,
        Exception excepcion,
        CancellationToken cancelacion)
    {
        var (estado, titulo, detalle) = ObtenerRespuesta(excepcion);

        if (estado == StatusCodes.Status500InternalServerError)
        {
            _registro.LogError(excepcion, "Error no controlado en {Ruta}", contexto.Request.Path);
        }

        contexto.Response.StatusCode = estado;

        await contexto.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = estado,
                Title = titulo,
                Detail = detalle,
                Instance = contexto.Request.Path
            },
            cancelacion);

        return true;
    }

    private static (int Estado, string Titulo, string Detalle) ObtenerRespuesta(Exception excepcion)
    {
        return excepcion switch
        {
            ExcepcionCredencialesInvalidas => (
                StatusCodes.Status401Unauthorized,
                "Credenciales inválidas",
                excepcion.Message),
            ExcepcionNoEncontrado => (
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                excepcion.Message),
            ExcepcionValidacion => (
                StatusCodes.Status400BadRequest,
                "Solicitud inválida",
                excepcion.Message),
            AntiforgeryValidationException => (
                StatusCodes.Status400BadRequest,
                "Solicitud no válida",
                "El token CSRF es inválido o expiró."),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Error interno",
                "Ocurrió un error inesperado.")
        };
    }
}
