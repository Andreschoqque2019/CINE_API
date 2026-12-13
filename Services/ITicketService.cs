using API_CINE.Dtos;
using API_CINE.Models;
namespace API_CINE.Services;

public interface ITicketService
{
    Task<List<Ticket>> ObtenerTodosAsync(UsuarioActual actual);
    Task<Ticket> ObtenerPorIdAsync(int id, UsuarioActual actual);

    Task<List<Ticket>> ListarTicketsDeClienteAsync(int clienteId, UsuarioActual actual);
    Task<Ticket> CrearAsync(TicketRequestDto dto);
    Task<Ticket> ActualizarAsync(int id, TicketRequestDto dto);
    Task EliminarAsync(int id);
}
