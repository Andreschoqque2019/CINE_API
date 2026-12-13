namespace API_CINE.Dtos;

// RESPUESTA DEL LOGIN Y DEL REFRESH
public class TokenResponse(string token, DateTime expira, string refreshToken, DateTime refreshExpira)
{
    public string Token { get; } = token;
    public DateTime Expira { get; } = expira;
    public string RefreshToken { get; } = refreshToken;
    public DateTime RefreshExpira { get; } = refreshExpira;
}
