
using GestordePasantiasEmpresariales.Application.Dtos.Supervisor;

namespace GestordePasantiasEmpresariales.Application.Contract
{
    public interface ISupervisorService
    {
        Task<IEnumerable<SupervisorResponseDto>> GetAllAsync();

        Task<SupervisorResponseDto?> GetByIdAsync(int id);

        Task<SupervisorResponseDto> CreateAsync(
            CreateSupervisorDto supervisorDto);

        Task<bool> UpdateAsync(
            int id, UpdateSupervisorDto supervisorDto);

        Task<bool> DeleteAsync(int id);
    }
}
