using System.ComponentModel.DataAnnotations;

namespace API_CINE.Dtos;

public class RegistroRequest
{
    [Required(ErrorMessage = "EL CORREO ES OBLIGATORIO")]
    [EmailAddress(ErrorMessage = "EL CORREO NO TIENE UN FORMATO VALIDO")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "LA CLAVE ES OBLIGATORIA")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "LA CLAVE DEBE TENER ENTRE 6 Y 50 CARACTERES")]
    public string Clave { get; set; } = "";

    // DATOS DEL CLIENTE ; SU EMAIL ES EL CORREO
    [Required(ErrorMessage = "EL NOMBRE ES OBLIGATORIO")]
    [StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "EL DNI ES OBLIGATORIO")]
    [RegularExpression(@"^\d{8}$", ErrorMessage = "EL DNI DEBE TENER 8 DIGITOS")]
    public string Dni { get; set; } = "";

    [StringLength(15)]
    public string? Telefono { get; set; }
}
