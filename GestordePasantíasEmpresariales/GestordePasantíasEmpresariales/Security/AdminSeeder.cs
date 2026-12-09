using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;
using Microsoft.AspNetCore.Identity;

namespace GestordePasantíasEmpresariales.Security
{
    public static class AdminSeeder
    {
        public static async Task InitializeAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            using var scope = services.CreateScope();

            var repository = scope.ServiceProvider
                .GetRequiredService<IUserRepository>();

            var passwordHasher = scope.ServiceProvider
                .GetRequiredService<IPasswordHasher<User>>();

            var name = configuration["Admin:Name"];
            var email = configuration["Admin:Email"];
            var password = configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            email = email.Trim().ToLowerInvariant();

            if (await repository.ExistsByEmailAsync(email))
            {
                return;
            }

            if (password.Length < 12 || password.Length > 128)
            {
                throw new InvalidOperationException(
                    "La contraseña debe tener entre 12 y 128 caracteres.");
            }

            var user = new User(name, email);

            var hash = passwordHasher.HashPassword(
                user,
                password);

            user.SetPasswordHash(hash);

            await repository.AddAsync(user);

            Console.WriteLine(
                "Usuario administrador creado correctamente.");
        }
    }
}
