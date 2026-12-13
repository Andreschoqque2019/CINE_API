using API_CINE.Models;

namespace API_CINE.Repository;

public interface ITicketRepository
{
    Task<List<Ticket>> ObtenerTodosAsync();

    Task<Ticket?> ObtenerPorIdAsync(int id);

    Task<List<Ticket>> ObtenerPorClienteAsync(int clienteId);

    Task<bool> ExisteAsientoOcupadoAsync(int peliculaId, DateTime fechaFuncion, string sala, string asiento, int idExcluir);

    Task AgregarAsync(Ticket ticket);

    Task ActualizarAsync(Ticket ticket);

    Task EliminarAsync(Ticket ticket);
}
