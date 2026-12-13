namespace API_CINE.Dtos;

// FORMATO UNICO DE LAS RESPUESTAS DE ERROR
public class ErrorResponse
{
    public int Estado { get; set; }
    public string Error { get; set; } = "";
    public string Mensaje { get; set; } = "";
    public string Ruta { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Now;

    public Dictionary<string, string[]>? Errores { get; set; }
}
