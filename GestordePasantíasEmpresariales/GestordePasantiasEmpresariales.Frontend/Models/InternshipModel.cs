using System.ComponentModel.DataAnnotations;

namespace GestordePasantiasEmpresariales.Frontend.Models
{
    public class InternshipModel : IValidatableObject
    {
        public int InternshipId { get; set; }

        [Required(ErrorMessage = "El titulo es obligatorio.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        public DateTime? StartDate { get; set; } = DateTime.Today;

        public DateTime? EndDate { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar un estudiante.")]
        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (StartDate.HasValue && EndDate.HasValue
                && EndDate.Value.Date < StartDate.Value.Date)
            {
                yield return new ValidationResult(
                    "La fecha final no puede ser anterior a la inicial.",
                    new[] { nameof(EndDate) });
            }
        }
    }
}
