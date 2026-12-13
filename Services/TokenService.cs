using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace API_CINE.Services;

// Fabrica el JWT ( JSON Web Token ) que el cliente recibe al hacer login.
public class ServicioToken(IConfiguration configuracion)
{
    // GENERA EL JWT (ACCESS TOKEN) CON CLAIMS DEL USUARIO (ID, NOMBRE, EMAIL Y ROLES), LO FIRMA Y DEVUELVE TOKEN + EXPIRACION
    public (string Token, DateTime Expira) Generar(IdentityUser usuario, IList<string> roles)
    {
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, usuario.Id),
            new(ClaimTypes.Name, usuario.UserName!),
            new(ClaimTypes.Email, usuario.Email!),
        ];

        // EL ROL VIAJA DENTRO DEL TOKEN : SIN ESTA LINEA , [Authorize(Roles = ...)] NUNCA PASA
        claims.AddRange(roles.Select(rol => new Claim(ClaimTypes.Role, rol)));

        // Encoding.UTF8.GetBytes(...) CONVIERTE LA CLAVE SECRETA (TEXTO) A BYTES PARA CREAR LA CLAVE DE FIRMA
        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracion["Jwt:Clave"]!));

        // SigningCredentials DEFINE CON QUE CLAVE Y ALGORITMO SE FIRMA EL TOKEN (HMAC SHA-256)
        var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);

        // DateTime.UtcNow TOMA LA FECHA/HORA ACTUAL EN UTC; AddMinutes(...) SUMA LOS MINUTOS CONFIGURADOS
        // int.Parse(...) CONVIERTE EL VALOR DE CONFIGURACION (STRING) A ENTERO
        DateTime expira = DateTime.UtcNow.AddMinutes(int.Parse(configuracion["Jwt:MinutosExpiracion"]!));
        // JwtSecurityToken ARMA EL OBJETO JWT CON EMISOR, AUDIENCIA, CLAIMS, EXPIRACION Y FIRMA
        var token = new JwtSecurityToken(
            issuer: configuracion["Jwt:Emisor"],
            audience: configuracion["Jwt:Audiencia"],
            claims: claims,
            expires: expira,
            signingCredentials: credenciales);
            
        // JwtSecurityTokenHandler().WriteToken(...) SERIALIZA EL JWT A STRING (EL TOKEN QUE RECIBE EL CLIENTE)
        string texto = new JwtSecurityTokenHandler().WriteToken(token);
        return (texto, expira);
    }
}
