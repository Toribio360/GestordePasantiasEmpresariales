
using System.ComponentModel.DataAnnotations;

namespace GestordePasantiasEmpresariales.Application.Dtos.Supervisor
{
    public class UpdateSupervisorDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(100)]
        public string Lastname { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Debe indicar una empresa válida.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "El cargo es obligatorio.")]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de contratación es obligatoria.")]
        public DateTime? HireDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
