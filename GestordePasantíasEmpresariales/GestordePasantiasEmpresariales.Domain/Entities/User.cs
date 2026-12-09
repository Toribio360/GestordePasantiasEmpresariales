using GestordePasantiasEmpresariales.Domain.Core;

namespace GestordePasantiasEmpresariales.Domain.Entities
{
    public class User : BaseEntity
    {
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public string Role { get; private set; } = "Administrador";

        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public User()
        {
        }

        public User(string name, string email)
        {
            Name = name.Trim();
            Email = email.Trim().ToLowerInvariant();
        }

        public void SetPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("El hash es obligatorio.");

            PasswordHash = passwordHash;
        }
    }
}
