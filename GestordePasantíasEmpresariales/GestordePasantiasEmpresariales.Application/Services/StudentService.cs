
using GestordePasantiasEmpresariales.Application.Contract;
using GestordePasantiasEmpresariales.Application.Dtos.Student;
using GestordePasantiasEmpresariales.Domain.Repository;
using GestordePasantiasEmpresariales.Domain.Entities;
namespace GestordePasantiasEmpresariales.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<IEnumerable<StudentResponseDto>> GetAllAsync()
        {
            var students = await _studentRepository.GetAllAsync();

            return students.Select(student => new StudentResponseDto
            {
                StudentId = student.StudentId,
                Name = student.Name,
                Lastname = student.Lastname,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Address = student.Address,
                IsActive = student.IsActive
            });
        }

        public async Task<StudentResponseDto?> GetByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
                return null;

            return new StudentResponseDto
            {
                StudentId = student.StudentId,
                Name = student.Name,
                Lastname = student.Lastname,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Address = student.Address,
                IsActive = student.IsActive
            };
        }


        public async Task<StudentResponseDto> CreateAsync(
            CreateStudentDto studentDto)
        {
            if (studentDto == null)
                throw new ArgumentNullException(nameof(studentDto));

            // Validar los campos obligatorios
            if (string.IsNullOrWhiteSpace(studentDto.Name))
                throw new ArgumentException("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(studentDto.Lastname))
                throw new ArgumentException("El apellido es obligatorio.");

            // Validar los demás campos mediante DataAnnotations
            var validationContext = new System.ComponentModel.DataAnnotations
                .ValidationContext(studentDto);

            System.ComponentModel.DataAnnotations.Validator.ValidateObject(
                studentDto,
                validationContext,
                validateAllProperties: true);

            // Crear la entidad Student
            var student = new Student
            {
                Name = studentDto.Name.Trim(),
                Lastname = studentDto.Lastname.Trim(),
                Email = studentDto.Email?.Trim() ?? string.Empty,
                PhoneNumber = studentDto.PhoneNumber?.Trim() ?? string.Empty,
                Address = studentDto.Address?.Trim() ?? string.Empty,
                IsActive = true
            };

            // Guardar utilizando el repositorio
            await _studentRepository.AddAsync(student);

            // Devolver la información del estudiante registrado
            return new StudentResponseDto
            {
                StudentId = student.StudentId,
                Name = student.Name,
                Lastname = student.Lastname,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Address = student.Address,
                IsActive = student.IsActive
            };
        }



        public async Task<bool> UpdateAsync(
            int id, UpdateStudentDto studentDto)
        {
            // Validar el identificador
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador del estudiante no es válido.");

            // Comprobar que el DTO no sea nulo
            if (studentDto == null)
                throw new ArgumentNullException(nameof(studentDto));

            // Validar nombre y apellido
            if (string.IsNullOrWhiteSpace(studentDto.Name))
                throw new ArgumentException("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(studentDto.Lastname))
                throw new ArgumentException("El apellido es obligatorio.");

            // Ejecutar las validaciones del DTO
            var validationContext =
                new System.ComponentModel.DataAnnotations.ValidationContext(studentDto);

            System.ComponentModel.DataAnnotations.Validator.ValidateObject(
                studentDto,
                validationContext,
                validateAllProperties: true);

            // Buscar el estudiante en la base de datos
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
                return false;

            // Actualizar los campos
            student.Name = studentDto.Name.Trim();
            student.Lastname = studentDto.Lastname.Trim();
            student.Email = studentDto.Email?.Trim() ?? string.Empty;
            student.PhoneNumber = studentDto.PhoneNumber?.Trim() ?? string.Empty;
            student.Address = studentDto.Address?.Trim() ?? string.Empty;
            student.IsActive = studentDto.IsActive;

            // Guardar los cambios
            await _studentRepository.UpdateAsync(student);

            return true;
        }



        public async Task<bool> DeleteAsync(int id)
        {
            // Validar el identificador del estudiante
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador del estudiante no es válido.");

            // Buscar el estudiante
            var student = await _studentRepository.GetByIdAsync(id);

            // Comprobar si existe
            if (student == null)
                return false;

            // Eliminar mediante el repositorio
            await _studentRepository.DeleteAsync(id);

            return true;
        }

    }
}
