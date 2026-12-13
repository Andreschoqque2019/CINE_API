namespace API_CINE.Dtos;

public class UsuarioResponse(string id, string correo, int? clienteId = null)
{
    public string Id { get; } = id;
    public string Correo { get; } = correo;
    public int? ClienteId { get; } = clienteId;
}
