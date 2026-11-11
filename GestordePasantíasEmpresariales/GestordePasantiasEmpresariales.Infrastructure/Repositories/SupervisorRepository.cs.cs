
using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;
using GestordePasantiasEmpresariales.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GestordePasantiasEmpresariales.Infrastructure.Repositories
{
    public class SupervisorRepository : ISupervisorRepository
    {
        private readonly ApplicationDbContext _context;

        public SupervisorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Supervisor>> GetAllAsync()
        {
            return await _context.Supervisors.ToListAsync();
        }

        public async Task<Supervisor?> GetByIdAsync(int id)
        {
            return await _context.Supervisors
                .FirstOrDefaultAsync(s => s.SupervisorId == id);
        }

        public async Task AddAsync(Supervisor supervisor)
        {
            await _context.Supervisors.AddAsync(supervisor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Supervisor supervisor)
        {
            _context.Supervisors.Update(supervisor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var supervisor = await _context.Supervisors.FindAsync(id);

            if (supervisor != null)
            {
                _context.Supervisors.Remove(supervisor);
                await _context.SaveChangesAsync();
            }
        }
    }
}
