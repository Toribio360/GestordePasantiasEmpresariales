

using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;
using GestordePasantiasEmpresariales.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestordePasantíasEmpresariales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InternshipController : ControllerBase
    {
        private readonly IInternshipRepository _internshipRepository;
        private readonly IStudentRepository _studentRepository;

        public InternshipController(
            IInternshipRepository internshipRepository,
            IStudentRepository studentRepository)
        {
            _internshipRepository = internshipRepository;
            _studentRepository = studentRepository;
        }

        // GET: api/Internship
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InternshipResponseDto>>> GetAll()
        {
            var internships = await _internshipRepository.GetAllAsync();

            var response = internships.Select(i => new InternshipResponseDto
            {
                InternshipId = i.InternshipId,
                Title = i.Title,
                Description = i.Description,
                StartDate = i.StartDate,
                EndDate = i.EndDate,
                StudentId = i.StudentId,
                StudentName = i.Student != null
                    ? $"{i.Student.Name} {i.Student.Lastname}"
                    : string.Empty
            }).ToList();

            return Ok(response);
        }

        // GET: api/Internship/1
        [HttpGet("{id}")]
        public async Task<ActionResult<InternshipResponseDto>> GetById(int id)
        {
            var internship = await _internshipRepository.GetByIdAsync(id);

            if (internship == null)
                return NotFound();

            var response = new InternshipResponseDto
            {
                InternshipId = internship.InternshipId,
                Title = internship.Title,
                Description = internship.Description,
                StartDate = internship.StartDate,
                EndDate = internship.EndDate,
                StudentId = internship.StudentId,
                StudentName = internship.Student != null
                    ? $"{internship.Student.Name} {internship.Student.Lastname}"
                    : string.Empty
            };

            return Ok(response);
        }

        // POST: api/Internship
        [HttpPost]
        public async Task<ActionResult<InternshipResponseDto>> Create(
            CreateInternshipDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title is required.");

            if (dto.StartDate == default)
                return BadRequest("StartDate is required.");

            if (dto.EndDate.HasValue &&
                dto.EndDate.Value < dto.StartDate)
            {
                return BadRequest(
                    "EndDate cannot be earlier than StartDate.");
            }

            var student = await _studentRepository.GetByIdAsync(dto.StudentId);

            if (student == null)
                return BadRequest("The specified student does not exist.");

            var internship = new Internship
            {
                Title = dto.Title,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                StudentId = dto.StudentId,
                IsActive = true
            };

            await _internshipRepository.AddAsync(internship);

            var response = new InternshipResponseDto
            {
                InternshipId = internship.InternshipId,
                Title = internship.Title,
                Description = internship.Description,
                StartDate = internship.StartDate,
                EndDate = internship.EndDate,
                StudentId = internship.StudentId,
                StudentName = $"{student.Name} {student.Lastname}"
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = internship.InternshipId },
                response
            );
        }

        // PUT: api/Internship/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateInternshipDto dto)
        {
            var existing = await _internshipRepository.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title is required.");

            if (dto.StartDate == default)
                return BadRequest("StartDate is required.");

            if (dto.EndDate.HasValue &&
                dto.EndDate.Value < dto.StartDate)
            {
                return BadRequest(
                    "EndDate cannot be earlier than StartDate.");
            }

            var student = await _studentRepository.GetByIdAsync(dto.StudentId);

            if (student == null)
                return BadRequest("The specified student does not exist.");

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;
            existing.StudentId = dto.StudentId;
            existing.IsActive = dto.IsActive;

            await _internshipRepository.UpdateAsync(existing);

            return NoContent();
        }

        // DELETE: api/Internship/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _internshipRepository.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            await _internshipRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}
