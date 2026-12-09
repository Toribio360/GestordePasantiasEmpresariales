using System.ComponentModel.DataAnnotations;

namespace GestordePasantiasEmpresariales.Application.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es valido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(128)]
        public string Password { get; set; } = string.Empty;
    }
}
