using Microsoft.AspNetCore.Identity;
using API_CINE.Dtos;
using API_CINE.Exceptions;
using API_CINE.Models;
using API_CINE.Repository;

namespace API_CINE.Services;

// EN ESTA CLASE SERVICIIO DE AUTENTICACION SE INYECTAN LOS SERVICIOS DE IDENTITY ( UserManager ) Y EL SERVICIO DE TOKEN ( ServicioToken ) Y EL REPOSITORIO DE CLIENTE ( IClienteRepository ) Y EL SERVICIO DE REFRESH TOKEN ( ServicioRefreshToken )

public class ServicioAutenticacion(
    UserManager<IdentityUser> gestorUsuarios, ServicioToken servicioToken, IClienteRepository clienteRepository,
    ServicioRefreshToken servicioRefreshToken)
{
    public const string ROL_POR_DEFECTO = "usuario";

    public async Task<UsuarioResponse> RegistrarAsync(RegistroRequest request)
    {
        IdentityUser? existente = await gestorUsuarios.FindByEmailAsync(request.Correo);
        if (existente != null)
        {
            throw new ConflictoException("YA EXISTE UN USUARIO CON ESE CORREO");
        }

        // VALIDAMOS EL DNI ANTES DE CREAR EL USUARIO PARA NO DEJAR UN USUARIO A MEDIAS
        if (await clienteRepository.ExisteDniAsync(request.Dni))
        {
            throw new ConflictoException("YA EXISTE UN CLIENTE CON ESE DNI");
        }

        // CreateAsync RECIBE LA CLAVE EN TEXTO PERO SOLO GUARDA SU HASH ( AspNetUsers.PasswordHash )
        IdentityUser usuario = new() { UserName = request.Correo, Email = request.Correo };
        IdentityResult resultado = await gestorUsuarios.CreateAsync(usuario, request.Clave);

        if (!resultado.Succeeded)
        {
            //JOIN ES PARA UNIR LOS MENSAJES DE ERROR EN UNA SOLA CADENA
            string errores = string.Join(" ", resultado.Errors.Select(e => e.Description));
            throw new ReglaNegocioException(errores);
        }

        await gestorUsuarios.AddToRoleAsync(usuario, ROL_POR_DEFECTO);

        // SE CREA EL CLIENTE VINCULADO AL USUARIO ; SI FALLA SE BORRA EL USUARIO ( NO DEJAR UN USUARIO SIN CLIENTE )
        try
        {
            // EL NEW() ES PARA INICIALIZAR EL OBJETO CON SUS PROPIEDADES ; SE PUEDE USAR EL CONSTRUCTOR O EL NEW() CON INICIALIZADOR DE OBJETOS
            Cliente cliente = new()
            {
                Nombre = request.Nombre,
                Dni = request.Dni,
                Email = request.Correo,
                Telefono = request.Telefono,
                UsuarioId = usuario.Id
            };
            await clienteRepository.AgregarAsync(cliente);
            return new(usuario.Id, usuario.Email!, cliente.Id);
        }
        catch
        {
            await gestorUsuarios.DeleteAsync(usuario);
            throw;
        }
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request)
    {
        IdentityUser? usuario = await gestorUsuarios.FindByEmailAsync(request.Correo);
        if (usuario == null)
        {
            throw new CredencialesInvalidasException();
        }

        bool claveCorrecta = await gestorUsuarios.CheckPasswordAsync(usuario, request.Clave);
        if (!claveCorrecta)
        {
            throw new CredencialesInvalidasException();
        }

        return await EmitirAsync(usuario);
    }

    // ROTACION : EL REFRESH TOKEN USADO QUEDA REVOCADO Y SE ENTREGA UN PAR NUEVO
    public async Task<TokenResponse> RefrescarAsync(RefreshRequest request)
    {
        string usuarioId = await servicioRefreshToken.ConsumirAsync(request.RefreshToken);
        IdentityUser? usuario = await gestorUsuarios.FindByIdAsync(usuarioId);
        if (usuario == null)
        {
            throw new RefreshTokenInvalidoException();
        }
        return await EmitirAsync(usuario);
    }

    public Task CerrarSesionAsync(RefreshRequest request)
        => servicioRefreshToken.RevocarAsync(request.RefreshToken);

    // ARMA EL ACCESS TOKEN + REFRESH TOKEN ; LOS ROLES SE LEEN DE LA BASE Y VIAJAN EN EL ACCESS TOKEN
    private async Task<TokenResponse> EmitirAsync(IdentityUser usuario)
    {
        IList<string> roles = await gestorUsuarios.GetRolesAsync(usuario);
        var acceso = servicioToken.Generar(usuario, roles);
        var refresh = await servicioRefreshToken.CrearAsync(usuario.Id);
        return new(acceso.Token, acceso.Expira, refresh.Token, refresh.Expira);
    }
}
