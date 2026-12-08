

using GestordePasantiasEmpresariales.Domain.Core;

namespace GestordePasantiasEmpresariales.Domain.Entities
{
    public class Supervisor : Person
    {
        public int SupervisorId { get; set; }

        public int CompanyId { get; set; }

        public string Position { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }

        // Constructor sin parámetros
        public Supervisor()
        {
        }

        // Constructor con parámetros
        public Supervisor(string name, string lastname)
            : base(name, lastname)
        {
        }

        // Implementación del método abstracto
        public override string GetRole()
        {
            return "Supervisor";
        }
    }
}
