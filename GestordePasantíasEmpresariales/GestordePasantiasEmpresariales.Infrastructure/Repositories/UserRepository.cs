using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;
using GestordePasantiasEmpresariales.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GestordePasantiasEmpresariales.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            string normalizedEmail = email.Trim().ToLowerInvariant();

            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            string normalizedEmail = email.Trim().ToLowerInvariant();

            return await _context.Users
                .AnyAsync(u => u.Email == normalizedEmail);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
