
namespace GestordePasantiasEmpresariales.Domain.Core
{
    public abstract class Person : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string Lastname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
    }
}
