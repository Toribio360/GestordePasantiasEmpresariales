

using GestordePasantiasEmpresariales.Application.Dtos.Student;

namespace GestordePasantiasEmpresariales.Application.Contract
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentResponseDto>> GetAllAsync();

        Task<StudentResponseDto?> GetByIdAsync(int id);

        Task<StudentResponseDto> CreateAsync(
            CreateStudentDto studentDto);

        Task<bool> UpdateAsync(
            int id, UpdateStudentDto studentDto);

        Task<bool> DeleteAsync(int id);
    }
}
