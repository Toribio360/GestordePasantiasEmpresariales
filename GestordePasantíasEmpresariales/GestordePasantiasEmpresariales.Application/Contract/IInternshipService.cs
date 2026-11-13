using GestordePasantiasEmpresariales.Application.Dtos.Internship;

namespace GestordePasantiasEmpresariales.Application.Contract
{
    public interface IInternshipService
    {
        Task<IEnumerable<InternshipResponseDto>> GetAllAsync();

        Task<InternshipResponseDto?> GetByIdAsync(int id);

        Task<InternshipResponseDto> CreateAsync(
            CreateInternshipDto internshipDto);

        Task<bool> UpdateAsync(
            int id,
            UpdateInternshipDto internshipDto);

        Task<bool> DeleteAsync(int id);
    }
}
