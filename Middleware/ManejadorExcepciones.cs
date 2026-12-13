using API_CINE.Dtos;
using API_CINE.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace API_CINE.Middleware;

// TODA EXCEPCION LANZADA LLEGA AQUI

public class ManejadorExcepciones : IExceptionHandler{
    private ILogger<ManejadorExcepciones> _logger;

    public ManejadorExcepciones(ILogger<ManejadorExcepciones> logger)
    {
        _logger = logger;
    }
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        int estado;
        string error;
        string mensaje = exception.Message;

        switch (exception)
        {
            case NoEncontradoException:
                estado = StatusCodes.Status404NotFound;
                error = "SOLICITUD NO ENCONTRADA";
                break;
            case ReglaNegocioException:
                estado = StatusCodes.Status400BadRequest;
                error = "SOLICITUD INVALIDA";
                break;
            case ConflictoException:
                estado = StatusCodes.Status409Conflict;
                error = "CONFLICTO ENCONTRADO";
                break;

            case CredencialesInvalidasException:
                estado = StatusCodes.Status401Unauthorized;
                error = "CREDENCIALES INVALIDAS ";
                break;

            case RefreshTokenInvalidoException:
                estado = StatusCodes.Status401Unauthorized;
                error = "REFRESH TOKEN INVALIDO";
                break;

            default:
                // ERROR INESPERADO : SE REGISTRA EN EL LOG
                _logger.LogError(exception, "OCURRIO UN BUG");
                estado = StatusCodes.Status500InternalServerError;
                error = "ERROR INTERNO DE CINE API";
                mensaje = "OCURRIO UN ERROR , INTENTALO MAS TARDE";
                break;
        }

        ErrorResponse respuesta = new ErrorResponse
        {
            Estado = estado,
            Error = error,
            Mensaje = mensaje,
            Ruta = context.Request.Path
        };
        context.Response.StatusCode = estado;
        await context.Response.WriteAsJsonAsync(respuesta, cancellationToken);
        return true;
    }
}
