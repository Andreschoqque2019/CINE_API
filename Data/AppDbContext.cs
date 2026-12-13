using API_CINE.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API_CINE.Data;

public class AppDbContext(DbContextOptions<AppDbContext> opciones) : IdentityDbContext<IdentityUser>(opciones)
{

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Pelicula> Peliculas => Set<Pelicula>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // NECESARIO PARA LAS TABLAS DE IDENTITY
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entidad =>
        {
            entidad.HasKey(c => c.Id);

            entidad.Property(c => c.Nombre).HasMaxLength(100).IsRequired();

            entidad.Property(c => c.Dni).HasMaxLength(8).IsRequired();

            entidad.Property(c => c.Email).HasMaxLength(100).IsRequired();

            entidad.Property(c => c.Telefono).HasMaxLength(15);

            // UN CLIENTE PERTENECE A UN USUARIO DE IDENTITY ( 1 A 1 ) , SI SE BORRA EL USUARIO EL CLIENTE QUEDA SIN VINCULAR
            // EL WITHONE() INDICA QUE EL USUARIO NO TIENE NAVEGACION HACIA CLIENTE ( NO HAY PROPIEDAD DE NAVEGACION EN IDENTITYUSER )
            // HASFOREIGNKEY() INDICA QUE LA CLAVE FORANEA ESTA EN CLIENTE ( USUARIOID ) , ONDELETE SETNULL : SI SE BORRA EL USUARIO EL CLIENTE QUEDA SIN VINCULAR
            // ONDELETE SETNULL : SI SE BORRA EL USUARIO EL CLIENTE QUEDA SIN VINCULAR OSEA QUE EL USUARIOID DEL CLIENTE SE PONE EN NULL
            entidad.HasOne<IdentityUser>()
                   .WithOne()
                   .HasForeignKey<Cliente>(c => c.UsuarioId)
                   .OnDelete(DeleteBehavior.SetNull);

            // HASINDEX() CREA UN INDICE EN LA COLUMNA USUARIOID , ISUNIQUE() INDICA QUE EL INDICE ES UNICO ( NO SE PUEDEN REPETIR VALORES ) , PERO VARIOS NULL SON VALIDOS EN SQLITE

            entidad.HasIndex(c => c.UsuarioId).IsUnique(); // VARIOS NULL SON VALIDOS EN UN INDICE UNICO DE SQLITE

            entidad.HasData(
                new Cliente(1, "Estefano", "72451234","Estefano@gmail.com"),
                new Cliente(2, "Rodrigo", "70112233","Rodrigo@gmail.com"),
                new Cliente(3, "Andres", "61226187","Andresito@gmail.com")
            );
        });

        modelBuilder.Entity<RefreshToken>(entidad =>
        {
            entidad.HasKey(r => r.Id);

            entidad.Property(r => r.UsuarioId).IsRequired();

            entidad.Property(r => r.TokenHash).HasMaxLength(64).IsRequired();

            entidad.HasIndex(r => r.TokenHash).IsUnique();

            // SI SE BORRA EL USUARIO SE BORRAN SUS REFRESH TOKENS
            entidad.HasOne<IdentityUser>()
                   .WithMany()
                   .HasForeignKey(r => r.UsuarioId)
                   .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Pelicula>(entidad =>
        {
           entidad.HasKey(p => p.Id);

           entidad.Property(p => p.Titulo).HasMaxLength(150).IsRequired();

           entidad.Property(p => p.Genero).HasMaxLength(50).IsRequired();

           entidad.Property(p => p.DuracionMin).IsRequired();

           entidad.Property(p => p.Clasificacion).HasMaxLength(10).IsRequired();

           entidad.HasData(
                new Pelicula(1, "IDAT VS ZEGEL LA SECUELA", "Drama", 175, "PG-13"),
                new Pelicula(2, "LAS AVENTURAS DE OCHUPE", "Comedia", 195, "PG-9"),
                new Pelicula(3, "AMOR DE ESPIA Y CEO DE NVIDIA ", "Romance", 120, "PG-18")
            );
        });

        modelBuilder.Entity<Ticket>(entidad =>
        {
           entidad.HasKey(p => p.Id);

           entidad.Property(p => p.ClienteId).IsRequired();

           entidad.Property(p => p.PeliculaId).IsRequired();

           entidad.Property(p => p.FechaFuncion).IsRequired();

           entidad.Property(p => p.Sala).HasMaxLength(20).IsRequired();

           entidad.Property(p => p.Asiento).HasMaxLength(10).IsRequired();

           // EL DECIMAL EN SQLITE SE GUARDA COMO TEXT
           entidad.Property(p => p.Precio).IsRequired();

           entidad.Property(p => p.Estado).HasMaxLength(20).IsRequired();
           // RESTRICT : NO SE PUEDE BORRAR UN CLIENTE CON TICKETS

           entidad.HasOne(t => t.Cliente)
                 .WithMany(c => c.Tickets)
                 .HasForeignKey(t => t.ClienteId)
                 .OnDelete(DeleteBehavior.Restrict);

           entidad.HasOne<Pelicula>()
                  .WithMany()
                  .HasForeignKey(t => t.PeliculaId)
                  .OnDelete(DeleteBehavior.Restrict);

           entidad.HasData(
                new Ticket(1, 2, 1, new DateTime(2026, 10, 15), "Sala 1", "F7", 10.0m),
                new Ticket(2, 3, 3, new DateTime(2026, 10, 20), "Sala 6", "G8", 30.0m),
                new Ticket(3, 1, 2, new DateTime(2026, 10, 12), "Sala 7", "H9", 20.0m)
            );
        });
    }
}
