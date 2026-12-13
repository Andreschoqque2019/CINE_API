namespace API_CINE.Exceptions;

// ERROR 401 : MENSAJE FIJO PARA NO REVELAR SI FALLO EL CORREO O LA CLAVE
public class CredencialesInvalidasException : Exception
{
    public CredencialesInvalidasException() : base("CORREO O CLAVE INCORRECTOS") { }
}
