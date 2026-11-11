
using GestordePasantiasEmpresariales.Domain.Core;

namespace GestordePasantiasEmpresariales.Domain.Entities
{
    public class Supervisor : Person
    {
        public int SupervisorId { get; set; }

        public int CompanyId { get; set; }

        public string Position { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }
    }
}
