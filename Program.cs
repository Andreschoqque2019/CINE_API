using API_CINE.Middleware;
using API_CINE.Data;
using API_CINE.Repository;
using API_CINE.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Conexion")));

builder.Services.AddIdentityCore<IdentityUser>(opciones =>
{
    opciones.Password.RequiredLength = 6;
    opciones.Password.RequireNonAlphanumeric = false;
    opciones.Password.RequireUppercase = false;
    opciones.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddScoped<ITicketRepository, TicketRepository>();

builder.Services.AddScoped<ITicketService, TicketService>();

builder.Services.AddScoped<IClienteRepository, ClienteRepository>();

builder.Services.AddScoped<IPeliculaRepository, PeliculaRepository>();

// CLASES CONCRETAS , SIN INTERFAZ

builder.Services.AddScoped<ServicioAutenticacion>();

builder.Services.AddScoped<ServicioToken>();

builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

builder.Services.AddScoped<ServicioRefreshToken>();

// CONFIGURACION JWT

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(opciones =>
{
    opciones.TokenValidationParameters = new()
    {

        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Emisor"],

        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audiencia"],

        ValidateLifetime = true,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Clave"]!)),

        ClockSkew = TimeSpan.Zero,

        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.Name
    };

    opciones.Events = new JwtBearerEvents
    {
        // 401 : SIN TOKEN , FIRMA INVALIDA O VENCIDO
        OnChallenge = async contexto =>
        {
            // HandleResponse EVITA EL 401 VACIO POR DEFECTO DE .NET
            contexto.HandleResponse();

            if (contexto.Response.HasStarted) return;

            string mensaje = contexto.AuthenticateFailure switch
            {
                null => "NO ESTAS AUTENTICADO , REGISTRATE O LOGUEATE",
                SecurityTokenExpiredException => "TOKEN EXPIRADO",
                _ => "TOKEN INVALIDO"
            };

            await RespuestasSeguridad.EscribirAsync(
                contexto.HttpContext, StatusCodes.Status401Unauthorized, "NO AUTENTICADO", mensaje);
        },

        // 403 : TOKEN VALIDO PERO SIN EL ROL REQUERIDO
        OnForbidden = contexto =>
            RespuestasSeguridad.EscribirAsync(
                contexto.HttpContext, StatusCodes.Status403Forbidden, "ACCESO DENEGADO",
                "NO TIENES PERMISOS PARA REALIZAR ESTA ACCION")
    };
});

builder.Services.AddAuthorization();

builder.Services.AddExceptionHandler<ManejadorExcepciones>();

builder.Services.AddProblemDetails();

var app = builder.Build();

// Migrate() AL ARRANCAR + SEMILLA DE ROLES Y ADMIN
using (var scope = app.Services.CreateScope())
{
    var contexto = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    contexto.Database.Migrate();

    var gestorRoles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    foreach (string rol in new[] { "admin", "usuario" })
    {
        if (!await gestorRoles.RoleExistsAsync(rol))
        {
            await gestorRoles.CreateAsync(new IdentityRole(rol));
        }
    }

    // ADMIN FIJO SOLO PARA DESARROLLO

    var gestorUsuarios = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    if (await gestorUsuarios.FindByEmailAsync("admin@cine.com") == null)
    {
        IdentityUser admin = new()
        {
            UserName = "admin@cine.com",
            Email = "admin@cine.com"
        };

        IdentityResult creado = await gestorUsuarios.CreateAsync(admin, "Admin123");

        if (creado.Succeeded)
        {
            await gestorUsuarios.AddToRoleAsync(admin, "admin");
        }
    }
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

