
using GestordePasantiasEmpresariales.Domain.Entities;

namespace GestordePasantiasEmpresariales.Domain.Repository
{
    public interface IInternshipRepository
    {
        Task<IEnumerable<Internship>> GetAllAsync();

        Task<Internship?> GetByIdAsync(int id);

        Task AddAsync(Internship internship);

        Task UpdateAsync(Internship internship);

        Task DeleteAsync(int id);
    }
}
