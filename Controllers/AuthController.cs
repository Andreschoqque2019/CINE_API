using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API_CINE.Dtos;
using API_CINE.Services;

namespace API_CINE.Controllers;

// CONTROALDOR PA

[ApiController]
[Route("api/auth")]
public class AuthController(ServicioAutenticacion servicio) : ControllerBase
{
    [HttpPost("registro")]

    public async Task<ActionResult<UsuarioResponse>> Registrar(RegistroRequest request)
    {
        UsuarioResponse usuario = await servicio.RegistrarAsync(request);
        return Created("/api/auth/yo", usuario);
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    {
        return Ok(await servicio.LoginAsync(request));
    }

    // SIN [Authorize] : EL REFRESH TOKEN ES LA CREDENCIAL ( EL ACCESS TOKEN PUEDE ESTAR VENCIDO )
    [HttpPost("refresh")]
    public async Task<ActionResult<TokenResponse>> Refrescar(RefreshRequest request)
    {
        return Ok(await servicio.RefrescarAsync(request));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> CerrarSesion(RefreshRequest request)
    {
        await servicio.CerrarSesionAsync(request);
        return NoContent();
    }

    [Authorize]
    [HttpGet("yo")]
    public ActionResult<UsuarioResponse> Yo()
    {
        // ID Y CORREO DEL USUARIO SALEN DE LOS CLAIMS DEL TOKEN
        // FINDFIRSTVALUE : BUSCA EL PRIMER CLAIM QUE COINCIDA CON EL TIPO INDICADO ( NAMEIDENTIFIER = ID DEL USUARIO , EMAIL = CORREO DEL USUARIO )
        string id = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        string correo = User.FindFirstValue(ClaimTypes.Email)!;
        return Ok(new UsuarioResponse(id, correo));
    }
}
