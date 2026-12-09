using System.ComponentModel.DataAnnotations;

namespace GestordePasantiasEmpresariales.Frontend.Models
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Introduce tu correo electrónico.")]
        [EmailAddress(ErrorMessage = "Introduce un correo válido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Introduce tu contraseña.")]
        [StringLength(128)]
        public string Password { get; set; } = string.Empty;
    }
}
