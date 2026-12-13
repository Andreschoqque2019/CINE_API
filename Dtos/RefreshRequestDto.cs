using System.ComponentModel.DataAnnotations;

namespace API_CINE.Dtos;

public class RefreshRequest
{
    [Required(ErrorMessage = "EL REFRESH TOKEN ES OBLIGATORIO")]
    public string RefreshToken { get; set; } = "";
}
