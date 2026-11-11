
using GestordePasantiasEmpresariales.Domain.Core;

namespace GestordePasantiasEmpresariales.Domain.Entities
{
    public class Student : Person
    {
        public int StudentId { get; set; }

        public string Address { get; set; } = string.Empty;

        public ICollection<Internship> Internships { get; set; }
            = new List<Internship>();
    }
}
