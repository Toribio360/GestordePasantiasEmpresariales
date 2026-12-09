
using System.ComponentModel.DataAnnotations;
using GestordePasantiasEmpresariales.Application.Contract;
using GestordePasantiasEmpresariales.Application.Dtos.Internship;
using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;

namespace GestordePasantiasEmpresariales.Application.Services
{
    public class InternshipService : IInternshipService
    {
        private readonly IInternshipRepository _internshipRepository;
        private readonly IStudentRepository _studentRepository;

        public InternshipService(
            IInternshipRepository internshipRepository,
            IStudentRepository studentRepository)
        {
            _internshipRepository = internshipRepository;
            _studentRepository = studentRepository;
        }

        // GET ALL
        public async Task<IEnumerable<InternshipResponseDto>> GetAllAsync()
        {
            var internships = await _internshipRepository.GetAllAsync();
            var response = new List<InternshipResponseDto>();

            foreach (var internship in internships)
            {
                response.Add(await MapToResponseAsync(internship));
            }

            return response;
        }

        // GET BY ID
        public async Task<InternshipResponseDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador de la pasantía no es válido.");

            var internship = await _internshipRepository.GetByIdAsync(id);

            if (internship == null)
                return null;

            return await MapToResponseAsync(internship);
        }

        // CREATE
        public async Task<InternshipResponseDto> CreateAsync(
            CreateInternshipDto internshipDto)
        {
            ArgumentNullException.ThrowIfNull(internshipDto);

            ValidateDto(internshipDto);

            ValidateInternshipData(
                internshipDto.Title,
                internshipDto.StartDate,
                internshipDto.EndDate);

            var student = await _studentRepository.GetByIdAsync(
                internshipDto.StudentId);

            if (student == null)
                throw new ArgumentException(
                    "El estudiante asignado no existe.");

            var internship = new Internship
            {
                Title = internshipDto.Title.Trim(),
                Description = internshipDto.Description?.Trim()
                    ?? string.Empty,
                StartDate = internshipDto.StartDate!.Value,
                EndDate = internshipDto.EndDate,
                StudentId = internshipDto.StudentId,
                IsActive = true
            };

            await _internshipRepository.AddAsync(internship);

            return new InternshipResponseDto
            {
                InternshipId = internship.InternshipId,
                Title = internship.Title,
                Description = internship.Description,
                StartDate = internship.StartDate,
                EndDate = internship.EndDate,
                StudentId = internship.StudentId,
                StudentName = $"{student.Name} {student.Lastname}",
                IsActive = internship.IsActive
            };
        }

        // UPDATE
        public async Task<bool> UpdateAsync(
            int id, UpdateInternshipDto internshipDto)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador de la pasantía no es válido.");

            ArgumentNullException.ThrowIfNull(internshipDto);

            ValidateDto(internshipDto);

            ValidateInternshipData(
                internshipDto.Title,
                internshipDto.StartDate,
                internshipDto.EndDate);

            var existing = await _internshipRepository.GetByIdAsync(id);

            if (existing == null)
                return false;

            var student = await _studentRepository.GetByIdAsync(
                internshipDto.StudentId);

            if (student == null)
                throw new ArgumentException(
                    "El estudiante asignado no existe.");

            existing.Title = internshipDto.Title.Trim();
            existing.Description = internshipDto.Description?.Trim()
                ?? string.Empty;
            existing.StartDate = internshipDto.StartDate!.Value;
            existing.EndDate = internshipDto.EndDate;
            existing.StudentId = internshipDto.StudentId;
            existing.IsActive = internshipDto.IsActive;

            await _internshipRepository.UpdateAsync(existing);

            return true;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador de la pasantía no es válido.");

            var internship = await _internshipRepository.GetByIdAsync(id);

            if (internship == null)
                return false;

            await _internshipRepository.DeleteAsync(id);

            return true;
        }

        // VALIDACIONES
        private static void ValidateDto(object dto)
        {
            Validator.ValidateObject(
                dto,
                new ValidationContext(dto),
                validateAllProperties: true);
        }

        private static void ValidateInternshipData(
            string title,
            DateTime? startDate,
            DateTime? endDate)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException(
                    "El título de la pasantía es obligatorio.");

            if (!startDate.HasValue ||
                startDate.Value == default)
                throw new ArgumentException(
                    "La fecha de inicio es obligatoria.");

            if (endDate.HasValue &&
                endDate.Value < startDate.Value)
                throw new ArgumentException(
                    "La fecha de finalización no puede ser anterior a la fecha de inicio.");
        }

        // CONVERTIR ENTIDAD A DTO
        private async Task<InternshipResponseDto> MapToResponseAsync(
            Internship internship)
        {
            var student = internship.Student;

            if (student == null)
            {
                student = await _studentRepository.GetByIdAsync(
                    internship.StudentId);
            }

            return new InternshipResponseDto
            {
                InternshipId = internship.InternshipId,
                Title = internship.Title,
                Description = internship.Description,
                StartDate = internship.StartDate,
                EndDate = internship.EndDate,
                StudentId = internship.StudentId,
                StudentName = student != null
                    ? $"{student.Name} {student.Lastname}"
                    : string.Empty,
                IsActive = internship.IsActive
            };
        }
    }
}
