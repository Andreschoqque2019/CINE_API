using System.Security.Cryptography;
using System.Text;
using API_CINE.Exceptions;
using API_CINE.Models;
using API_CINE.Repository;

namespace API_CINE.Services;

// LOGICA DE REFRESH TOKENS : EN LA BD SOLO SE GUARDA EL HASH SHA-256, NUNCA EL TOKEN REAL

// EL BASB ES UN TOKEN DE ACCESO ( JWT ) QUE EXPIRA RAPIDO ( 15 MINUTOS ) Y SE USA PARA AUTENTICAR AL USUARIO EN CADA PETICION

// LA CLASE SERVICIOREFRESHTOKEN INYECTA EL REPOSITORIO DE REFRESH TOKEN ( IRefreshTokenRepository ) Y LA

// CONFIGURACION ( IConfiguration ) PARA LEER EL TIEMPO DE EXPIRACION DEL REFRESH TOKEN
public class ServicioRefreshToken(IRefreshTokenRepository repositorio, IConfiguration configuracion)
{
    //Encoding.UTF8.GetBytes(token) → convierte el token (texto) a bytes.
    //SHA256.HashData(...) → calcula el hash SHA-256 y devuelve 32 bytes.
    //Convert.ToHexString(...) → convierte esos 32 bytes a un string hex de 64 caracteres (ej. "A1B2..."), que es lo que se guarda en la BD (TokenHash).
    public static string Hashear(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    // "hola123" → bytes

    // CREA UN REFRESH TOKEN ALEATORIO, GUARDA SOLO SU HASH EN BD Y DEVUELVE EL TOKEN EN TEXTO PLANO + EXPIRACION
    // EL TOKEN EN TEXTO PLANO SOLO SE DEVUELVE AQUI
    public async Task<(string Token, DateTime Expira)> CrearAsync(string usuarioId)
    {
        // RandomNumberGenerator.GetBytes(64) GENERA 64 BYTES ALEATORIOS SEGUROS
        // Convert.ToBase64String(...) CONVIERTE ESOS BYTES A TEXTO (BASE64) PARA USARLO COMO TOKEN
        string token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        // DateTime.UtcNow OBTIENE LA FECHA/HORA ACTUAL EN UTC
        DateTime ahora = DateTime.UtcNow;
        // AddDays(...) SUMA LOS DIAS CONFIGURADOS; int.Parse(...) CONVIERTE EL STRING DE CONFIG A ENTERO
        DateTime expira = ahora.AddDays(int.Parse(configuracion["Jwt:DiasRefreshToken"]!));

        await repositorio.AgregarAsync(new RefreshToken
        {
            UsuarioId = usuarioId,
            TokenHash = Hashear(token),
            CreadoEn = ahora,
            Expira = expira
        });

        return (token, expira);
    }

    // VALIDA EL REFRESH TOKEN (POR HASH), LO REVOCA (ROTACION) Y DEVUELVE EL ID DEL USUARIO DUEÑO
    // VALIDA Y REVOCA ( ROTACION ) ; DEVUELVE EL ID DEL USUARIO
    public async Task<string> ConsumirAsync(string token)
    {
        RefreshToken? guardado = await repositorio.ObtenerPorHashAsync(Hashear(token));
        if (guardado == null || guardado.EstaRevocado || guardado.EstaExpirado)
        {
            throw new RefreshTokenInvalidoException();
        }

        guardado.RevocadoEn = DateTime.UtcNow;
        await repositorio.GuardarAsync();
        return guardado.UsuarioId;
    }

    // REVOCA UN REFRESH TOKEN (LOGOUT): SI EXISTE Y NO ESTA REVOCADO, MARCA RevocadoEn; SI NO, NO REVELA NADA
    public async Task RevocarAsync(string token)
    {
        RefreshToken? guardado = await repositorio.ObtenerPorHashAsync(Hashear(token));
        if (guardado is { EstaRevocado: false })
        {
            guardado.RevocadoEn = DateTime.UtcNow;
            await repositorio.GuardarAsync();
        }
        // SI NO EXISTE, LOGOUT IGUAL RESPONDE 204 ( NO REVELAMOS NADA )
    }
}
