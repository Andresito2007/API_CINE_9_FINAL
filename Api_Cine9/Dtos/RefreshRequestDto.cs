using System.ComponentModel.DataAnnotations;

namespace Api_Cine9.Dtos;

public class RefreshRequest
{
    [Required(ErrorMessage = "EL REFRESH TOKEN ES OBLIGATORIO")]
    public string RefreshToken { get; set; } = "";
}
