using API_CINE.Models;

namespace API_CINE.Repository;

public interface IClienteRepository
{
    Task<List<Cliente>> ObtenerTodosAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task<Cliente?> ObtenerPorUsuarioIdAsync(string usuarioId);
    Task<bool> ExisteDniAsync(string dni);

    // PARA USO FUTURO
    Task AgregarAsync(Cliente cliente);

    Task ActualizarAsync(Cliente cliente);

    Task EliminarAsync(Cliente cliente);
}
