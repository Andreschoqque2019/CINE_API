using Microsoft.EntityFrameworkCore;
using API_CINE.Data;
using API_CINE.Models;

namespace API_CINE.Repository;

public class PeliculaRepository(AppDbContext _contexto) : IPeliculaRepository
{

    public async Task<List<Pelicula>> ObtenerTodosAsync()
    {
        return await _contexto.Peliculas.ToListAsync();
    }

    public async Task<Pelicula?> ObtenerPorIdAsync(int id)
    {
        return await _contexto.Peliculas.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AgregarAsync(Pelicula pelicula)
    {
        _contexto.Peliculas.Add(pelicula);
        await _contexto.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Pelicula pelicula)
    {
        _contexto.Peliculas.Update(pelicula);
        await _contexto.SaveChangesAsync();
    }

    public async Task EliminarAsync(Pelicula pelicula)
    {
        _contexto.Peliculas.Remove(pelicula);
        await _contexto.SaveChangesAsync();
    }
}
