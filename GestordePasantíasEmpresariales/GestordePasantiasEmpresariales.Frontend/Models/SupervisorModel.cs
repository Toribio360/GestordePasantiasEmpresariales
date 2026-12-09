using System.ComponentModel.DataAnnotations;

namespace GestordePasantiasEmpresariales.Frontend.Models
{
    public class SupervisorModel
    {
        public int SupervisorId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(100)]
        public string Lastname { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es valido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El telefono es obligatorio.")]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Debe indicar una empresa valida.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "El cargo es obligatorio.")]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de contratacion es obligatoria.")]
        public DateTime? HireDate { get; set; } = DateTime.Today;

        public bool IsActive { get; set; } = true;
    }
}
