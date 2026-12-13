using API_CINE.Dtos;
using API_CINE.Exceptions;
using API_CINE.Models;
using API_CINE.Repository;

namespace API_CINE.Services;

public class TicketService : ITicketService
{
    private ITicketRepository _ticketRepository;

    private IClienteRepository _clienteRepository;

    private IPeliculaRepository _peliculaRepository;

    public TicketService(ITicketRepository ticketRepository,IClienteRepository clienteRepository,IPeliculaRepository peliculaRepository)

    {
      _ticketRepository = ticketRepository;
      _clienteRepository = clienteRepository;
      _peliculaRepository = peliculaRepository;
    }

    // ADMIN VE TODOS LOS TICKETS ; USUARIO SOLO LOS DE SU CLIENTE
    public async Task<List<Ticket>> ObtenerTodosAsync(UsuarioActual actual)
    {
        if (actual.EsAdmin)
        {
            return await _ticketRepository.ObtenerTodosAsync();
        }

        Cliente? propio = await _clienteRepository.ObtenerPorUsuarioIdAsync(actual.Id);
        if (propio == null) return []; // USUARIO SIN CLIENTE ( REGISTRADO ANTES DE ESTE CAMBIO )
        return await _ticketRepository.ObtenerPorClienteAsync(propio.Id);
    }

    // UN USUARIO SOLO PUEDE VER UN TICKET SI ES DE SU CLIENTE
    public async Task<Ticket> ObtenerPorIdAsync(int id, UsuarioActual actual)
    {
        Ticket ticket = await BuscarAsync(id);

        if (!actual.EsAdmin)
        {
            Cliente? propio = await _clienteRepository.ObtenerPorUsuarioIdAsync(actual.Id);
            if (propio == null || ticket.ClienteId != propio.Id)
            {
                // 404 Y NO 403 : NO REVELAMOS QUE EL TICKET EXISTE
                throw new NoEncontradoException($"NO SE ECONTRO EL TICKET CON ID DE {id}");
            }
        }
        return ticket;
    }

    // DEVUELVE Ticket ( NO Ticket? ) : SI NO EXISTE LANZA NoEncontradoException , NUNCA RETORNA NULL
    private async Task<Ticket> BuscarAsync(int id)
    {
        Ticket? ticket = await _ticketRepository.ObtenerPorIdAsync(id);

        if (ticket == null)
        {
            throw new NoEncontradoException($"NO SE ECONTRO EL TICKET CON ID DE {id}");
        }
        return ticket;
    }

    public async Task<List<Ticket>> ListarTicketsDeClienteAsync(int clienteId, UsuarioActual actual)
    {
        if (!actual.EsAdmin)
        {
            Cliente? propio = await _clienteRepository.ObtenerPorUsuarioIdAsync(actual.Id);
            if (propio == null || propio.Id != clienteId)
            {
                throw new NoEncontradoException($"NO EXISTE EL CLIENTE CON ID {clienteId}");
            }
        }

        if (await _clienteRepository.ObtenerPorIdAsync(clienteId) == null)
        {
            throw new NoEncontradoException($"NO EXISTE EL CLIENTE CON ID {clienteId}");
        }

        return await _ticketRepository.ObtenerPorClienteAsync(clienteId);
    }

    public async Task<Ticket> CrearAsync(TicketRequestDto dto)
    {
        // await OBLIGATORIO : SIN EL , LAS EXCEPCIONES DE LA VALIDACION SE PIERDEN Y EL TICKET SE GUARDA IGUAL
        await ValidarDatosAsync(dto, idActual: 0);

        Ticket nuevo = new Ticket{
             // EL ID LO GENERA SQLITE
             Estado = "Activo"
            };

        CopiarDatos(dto, nuevo);

        await _ticketRepository.AgregarAsync(nuevo);

        return nuevo;
    }
    public async Task<Ticket> ActualizarAsync(int id, TicketRequestDto dto)
    {
        Ticket ticket = await BuscarAsync(id);

        await ValidarDatosAsync(dto, idActual: id);
        CopiarDatos(dto, ticket);
        await _ticketRepository.ActualizarAsync(ticket);

        return ticket;
    }
    public async Task EliminarAsync(int id)
    {
        Ticket ticket = await BuscarAsync(id);
        await _ticketRepository.EliminarAsync(ticket);
    }

    private async Task ValidarDatosAsync(TicketRequestDto dto, int idActual)
    {
        if (await _clienteRepository.ObtenerPorIdAsync(dto.ClienteId) == null)
        {
            throw new NoEncontradoException($"NO EXISTE EL CLIENTE CON ID {dto.ClienteId}");
        }

        if (await _peliculaRepository.ObtenerPorIdAsync(dto.PeliculaId) == null)
        {
            throw new NoEncontradoException($"NO EXISTE LA PELICULA CON ID   {dto.PeliculaId}");
        }
        // OCUPADO = YA HAY UN TICKET ACTIVO CON LA MISMA PELICULA , FECHA , SALA Y ASIENTO ( CONSULTA DIRECTA EN LA BD )
        // idActual : 0 AL CREAR , EL id DEL TICKET AL ACTUALIZAR ( PARA QUE NO CHOQUE CONSIGO MISMO )
        bool asientoOcupado = await _ticketRepository.ExisteAsientoOcupadoAsync(
            dto.PeliculaId, dto.FechaFuncion!.Value, dto.Sala, dto.Asiento, idExcluir: idActual);

        if (asientoOcupado)
        {
            throw new ConflictoException($"EL ASIENTO {dto.Asiento.ToUpper()} YA ESTA VENDIDO PARA OTRA FUNCION.");
        }
    }
    private static void CopiarDatos(TicketRequestDto dto, Ticket ticket)
    {
        ticket.ClienteId = dto.ClienteId;
        ticket.PeliculaId = dto.PeliculaId;
        ticket.FechaFuncion = dto.FechaFuncion!.Value;
        ticket.Sala = dto.Sala;
        ticket.Asiento = dto.Asiento.ToUpper();
        ticket.Precio = dto.Precio;
    }
}
