

namespace GestordePasantiasEmpresariales.Domain.Core
{
    public abstract class Person : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string Lastname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        // Constructor sin parámetros
        protected Person()
        {
        }

        // Constructor con parámetros
        protected Person(string name, string lastname)
        {
            Name = name;
            Lastname = lastname;
        }

        // Método normal
        public string GetFullName()
        {
            return $"{Name} {Lastname}";
        }

        // Sobrecarga de método
        public string GetFullName(bool lastnameFirst)
        {
            return lastnameFirst
                ? $"{Lastname}, {Name}"
                : GetFullName();
        }

        // Método abstracto
        public abstract string GetRole();
    }
}
