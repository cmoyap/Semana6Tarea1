using Microsoft.AspNetCore.Antiforgery;

namespace Productos.Api.Middleware;

public class MiddlewareAntiforgery
{
    private readonly RequestDelegate _siguiente;
    private readonly IAntiforgery _antiforgery;

    public MiddlewareAntiforgery(RequestDelegate siguiente, IAntiforgery antiforgery)
    {
        _siguiente = siguiente;
        _antiforgery = antiforgery;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        var metodo = contexto.Request.Method;
        var requiereValidacion = HttpMethods.IsPost(metodo)
            || HttpMethods.IsPut(metodo)
            || HttpMethods.IsPatch(metodo)
            || HttpMethods.IsDelete(metodo);

        if (requiereValidacion)
        {
            await _antiforgery.ValidateRequestAsync(contexto);
        }

        await _siguiente(contexto);
    }
}
