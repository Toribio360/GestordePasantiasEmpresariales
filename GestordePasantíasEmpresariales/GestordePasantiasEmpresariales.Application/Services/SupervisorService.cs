
using System.ComponentModel.DataAnnotations;
using GestordePasantiasEmpresariales.Application.Contract;
using GestordePasantiasEmpresariales.Application.Dtos.Supervisor;
using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;

namespace GestordePasantiasEmpresariales.Application.Services
{
    public class SupervisorService : ISupervisorService
    {
        private readonly ISupervisorRepository _supervisorRepository;

        public SupervisorService(
            ISupervisorRepository supervisorRepository)
        {
            _supervisorRepository = supervisorRepository;
        }

        // GET ALL
        public async Task<IEnumerable<SupervisorResponseDto>> GetAllAsync()
        {
            var supervisors = await _supervisorRepository.GetAllAsync();

            return supervisors.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<SupervisorResponseDto?> GetByIdAsync(int id)
        {
            ValidateId(id);

            var supervisor = await _supervisorRepository.GetByIdAsync(id);

            if (supervisor == null)
                return null;

            return MapToResponse(supervisor);
        }

        // CREATE
        public async Task<SupervisorResponseDto> CreateAsync(
            CreateSupervisorDto supervisorDto)
        {
            ArgumentNullException.ThrowIfNull(supervisorDto);

            ValidateSupervisor(
                supervisorDto,
                supervisorDto.Name,
                supervisorDto.Lastname,
                supervisorDto.Email,
                supervisorDto.PhoneNumber,
                supervisorDto.Position,
                supervisorDto.HireDate);

            var supervisor = new Supervisor
            {
                Name = supervisorDto.Name.Trim(),
                Lastname = supervisorDto.Lastname.Trim(),
                Email = supervisorDto.Email.Trim(),
                PhoneNumber = supervisorDto.PhoneNumber.Trim(),
                CompanyId = supervisorDto.CompanyId,
                Position = supervisorDto.Position.Trim(),
                HireDate = supervisorDto.HireDate!.Value,
                IsActive = true
            };

            await _supervisorRepository.AddAsync(supervisor);

            return MapToResponse(supervisor);
        }

        // UPDATE
        public async Task<bool> UpdateAsync(
            int id,
            UpdateSupervisorDto supervisorDto)
        {
            ValidateId(id);
            ArgumentNullException.ThrowIfNull(supervisorDto);

            ValidateSupervisor(
                supervisorDto,
                supervisorDto.Name,
                supervisorDto.Lastname,
                supervisorDto.Email,
                supervisorDto.PhoneNumber,
                supervisorDto.Position,
                supervisorDto.HireDate);

            var existing = await _supervisorRepository.GetByIdAsync(id);

            if (existing == null)
                return false;

            existing.Name = supervisorDto.Name.Trim();
            existing.Lastname = supervisorDto.Lastname.Trim();
            existing.Email = supervisorDto.Email.Trim();
            existing.PhoneNumber = supervisorDto.PhoneNumber.Trim();
            existing.CompanyId = supervisorDto.CompanyId;
            existing.Position = supervisorDto.Position.Trim();
            existing.HireDate = supervisorDto.HireDate!.Value;
            existing.IsActive = supervisorDto.IsActive;

            await _supervisorRepository.UpdateAsync(existing);

            return true;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            ValidateId(id);

            var existing = await _supervisorRepository.GetByIdAsync(id);

            if (existing == null)
                return false;

            await _supervisorRepository.DeleteAsync(id);

            return true;
        }

        // VALIDAR ID
        private static void ValidateId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador del supervisor no es válido.");
        }

        // VALIDAR DATOS
        private static void ValidateSupervisor(
            object dto,
            string name,
            string lastname,
            string email,
            string phoneNumber,
            string position,
            DateTime? hireDate)
        {
            Validator.ValidateObject(
                dto,
                new ValidationContext(dto),
                validateAllProperties: true);

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(lastname))
                throw new ArgumentException(
                    "El apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(
                    "El correo electrónico es obligatorio.");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException(
                    "El teléfono es obligatorio.");

            if (string.IsNullOrWhiteSpace(position))
                throw new ArgumentException(
                    "El cargo del supervisor es obligatorio.");

            if (!hireDate.HasValue || hireDate.Value == default)
                throw new ArgumentException(
                    "La fecha de contratación es obligatoria.");
        }

        // CONVERTIR ENTIDAD A DTO
        private static SupervisorResponseDto MapToResponse(
            Supervisor supervisor)
        {
            return new SupervisorResponseDto
            {
                SupervisorId = supervisor.SupervisorId,
                Name = supervisor.Name,
                Lastname = supervisor.Lastname,
                Email = supervisor.Email,
                PhoneNumber = supervisor.PhoneNumber,
                CompanyId = supervisor.CompanyId,
                Position = supervisor.Position,
                HireDate = supervisor.HireDate,
                IsActive = supervisor.IsActive
            };
        }
    }
}
