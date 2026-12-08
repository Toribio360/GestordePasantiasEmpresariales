

using GestordePasantiasEmpresariales.Domain.Core;

namespace GestordePasantiasEmpresariales.Domain.Entities
{
    public class Student : Person
    {
        public int StudentId { get; set; }

        public string Address { get; set; } = string.Empty;

        public ICollection<Internship> Internships { get; set; }
            = new List<Internship>();

        // Constructor sin parámetros
        public Student()
        {
        }

        // Constructor con parámetros
        public Student(string name, string lastname)
            : base(name, lastname)
        {
        }

        // Implementación del método abstracto
        public override string GetRole()
        {
            return "Estudiante";
        }
    }
}
