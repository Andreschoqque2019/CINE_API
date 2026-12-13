using API_CINE.Dtos;

namespace API_CINE.Middleware;
// ESCRIBE LOS 401 Y 403 CON EL MISMO FORMATO ( ErrorResponse )

//RespuestasSeguridad arma las respuestas HTTP de error de seguridad (401/403) con el formato ErrorResponse (Estado, Error, Mensaje, Ruta), y lo usa Program.cs en los eventos JWT:


public static class RespuestasSeguridad
// STATIC : NO SE INSTANCIA, SOLO SE USA SU METODO

// TASK ES LA REPRESENTACION DE UNA OPERACION ASINCRONZA
// QUE LA OPERACION ESTA EN PROCESO Y PUEDE COMPLETARSE EN EL FUTURO

{
    // ESTO PARA QUE EL MIDDLEWARE DEL ARCHIVO PROGRAM PUEDA USARLO : NO SE PUEDE INYECTAR DEPENDENCIAS EN UN MIDDLEWARE, SOLO SE PUEDE USAR EL CONTEXTO HTTP
    public static Task EscribirAsync(HttpContext contexto, int estado, string error, string mensaje)
    {
        ErrorResponse respuesta = new()
        {
            Estado = estado,
            Error = error,
            Mensaje = mensaje,
            Ruta = contexto.Request.Path
        };

        contexto.Response.StatusCode = estado;
        return contexto.Response.WriteAsJsonAsync(respuesta);
    }
}
