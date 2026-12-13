namespace API_CINE.Exceptions;

// ERROR 401 : TOKEN INEXISTENTE , VENCIDO O REVOCADO
public class RefreshTokenInvalidoException : Exception
{
    public RefreshTokenInvalidoException() : base("REFRESH TOKEN INVALIDO. INICIA SESION DE NUEVO") { }
}
