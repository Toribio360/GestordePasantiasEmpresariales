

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

        // Constructor sin parámetros
        public Internship()
        {
        }

        // Constructor con parámetros
        public Internship(string title, DateTime startDate, int studentId)
        {
            Title = title;
            StartDate = startDate;
            StudentId = studentId;
        }

        // Constructor sobrecargado
        public Internship(
            string title,
            string description,
            DateTime startDate,
            DateTime? endDate,
            int studentId)
            : this(title, startDate, studentId)
        {
            Description = description;
            EndDate = endDate;
        }

        // Determinar si la pasantía está vigente
        public bool IsInProgress()
        {
            return IsInProgress(DateTime.Today);
        }

        // Sobrecarga del método
        public bool IsInProgress(DateTime date)
        {
            return IsActive
                && StartDate.Date <= date.Date
                && (!EndDate.HasValue ||
                    EndDate.Value.Date >= date.Date);
        }
    }
}

