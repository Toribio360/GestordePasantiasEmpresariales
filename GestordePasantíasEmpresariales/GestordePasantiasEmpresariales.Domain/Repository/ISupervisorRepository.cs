
using GestordePasantiasEmpresariales.Domain.Entities;

namespace GestordePasantiasEmpresariales.Domain.Repository
{
    public interface ISupervisorRepository
    {
        Task<IEnumerable<Supervisor>> GetAllAsync();

        Task<Supervisor?> GetByIdAsync(int id);

        Task AddAsync(Supervisor supervisor);

        Task UpdateAsync(Supervisor supervisor);

        Task DeleteAsync(int id);
    }
}
