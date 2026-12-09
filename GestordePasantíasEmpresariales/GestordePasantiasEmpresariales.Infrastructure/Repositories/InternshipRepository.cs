
using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;
using GestordePasantiasEmpresariales.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GestordePasantiasEmpresariales.Infrastructure.Repositories
{
    public class InternshipRepository : IInternshipRepository
    {
        private readonly ApplicationDbContext _context;

        public InternshipRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Internship>> GetAllAsync()
        {
            return await _context.Internships
                .Include(i => i.Student)
                .ToListAsync();
        }

        public async Task<Internship?> GetByIdAsync(int id)
        {
            return await _context.Internships
                .Include(i => i.Student)
                .FirstOrDefaultAsync(i => i.InternshipId == id);
        }

        public async Task AddAsync(Internship internship)
        {
            await _context.Internships.AddAsync(internship);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Internship internship)
        {
            _context.Internships.Update(internship);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var internship = await _context.Internships.FindAsync(id);

            if (internship != null)
            {
                _context.Internships.Remove(internship);
                await _context.SaveChangesAsync();
            }
        }
    }
}
