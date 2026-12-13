using API_CINE.Models;

namespace API_CINE.Repository;

public interface IPeliculaRepository
{
    Task<List<Pelicula>> ObtenerTodosAsync();
    Task<Pelicula?> ObtenerPorIdAsync(int id);

    // PARA USO FUTURO
    Task AgregarAsync(Pelicula pelicula);

    Task ActualizarAsync(Pelicula pelicula);

    Task EliminarAsync(Pelicula pelicula);
}
