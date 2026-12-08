
using GestordePasantiasEmpresariales.Domain.Core;
using System.ComponentModel.DataAnnotations;

namespace GestordePasantiasEmpresariales.Domain.Entities
{
    public class Internship : BaseEntity
    {
        public int InternshipId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int StudentId { get; set; }

        public Student? Student { get; set; }
    }
}
