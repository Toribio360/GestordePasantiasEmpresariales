
using System.ComponentModel.DataAnnotations;

namespace GestordePasantiasEmpresariales.Application.Dtos.Student
{
    public class UpdateStudentDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(100)]
        public string Lastname { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
