


using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;
using GestordePasantiasEmpresariales.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestordePasantíasEmpresariales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        // GET: api/Student
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetAll()
        {
            var students = await _studentRepository.GetAllAsync();

            var response = students.Select(s => new StudentResponseDto
            {
                StudentId = s.StudentId,
                Name = s.Name,
                Lastname = s.Lastname,
                Email = s.Email,
                PhoneNumber = s.PhoneNumber,
                Address = s.Address,
                IsActive = s.IsActive
            });

            return Ok(response);
        }

        // GET: api/Student/1
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentResponseDto>> GetById(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
                return NotFound();

            var response = new StudentResponseDto
            {
                StudentId = student.StudentId,
                Name = student.Name,
                Lastname = student.Lastname,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Address = student.Address,
                IsActive = student.IsActive
            };

            return Ok(response);
        }

        // POST: api/Student
        [HttpPost]
        public async Task<ActionResult<StudentResponseDto>> Create(
            CreateStudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Lastname = dto.Lastname,
                Email = dto.Email ?? string.Empty,
                PhoneNumber = dto.PhoneNumber ?? string.Empty,
                Address = dto.Address ?? string.Empty,
                IsActive = true
            };

            await _studentRepository.AddAsync(student);

            var response = new StudentResponseDto
            {
                StudentId = student.StudentId,
                Name = student.Name,
                Lastname = student.Lastname,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Address = student.Address,
                IsActive = student.IsActive
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = student.StudentId },
                response
            );
        }

        // PUT: api/Student/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateStudentDto dto)
        {
            var existing = await _studentRepository.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            existing.Name = dto.Name;
            existing.Lastname = dto.Lastname;
            existing.Email = dto.Email ?? string.Empty;
            existing.PhoneNumber = dto.PhoneNumber ?? string.Empty;
            existing.Address = dto.Address ?? string.Empty;
            existing.IsActive = dto.IsActive;

            await _studentRepository.UpdateAsync(existing);

            return NoContent();
        }

        // DELETE: api/Student/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _studentRepository.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            await _studentRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}
