

using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;
using Microsoft.AspNetCore.Mvc;

namespace GestordePasantíasEmpresariales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupervisorController : ControllerBase
    {
        private readonly ISupervisorRepository _supervisorRepository;

        public SupervisorController(
            ISupervisorRepository supervisorRepository)
        {
            _supervisorRepository = supervisorRepository;
        }

        // GET: api/Supervisor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Supervisor>>> GetAll()
        {
            var supervisors = await _supervisorRepository.GetAllAsync();

            return Ok(supervisors);
        }

        // GET: api/Supervisor/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Supervisor>> GetById(int id)
        {
            var supervisor = await _supervisorRepository.GetByIdAsync(id);

            if (supervisor == null)
                return NotFound();

            return Ok(supervisor);
        }

        // POST: api/Supervisor
        [HttpPost]
        public async Task<ActionResult<Supervisor>> Create(
            Supervisor supervisor)
        {
            if (supervisor == null ||
                string.IsNullOrWhiteSpace(supervisor.Name) ||
                string.IsNullOrWhiteSpace(supervisor.Lastname) ||
                string.IsNullOrWhiteSpace(supervisor.Email))
            {
                return BadRequest(
                    "Name, Lastname and Email are required."
                );
            }

            supervisor.IsActive = true;

            await _supervisorRepository.AddAsync(supervisor);

            return CreatedAtAction(
                nameof(GetById),
                new { id = supervisor.SupervisorId },
                supervisor
            );
        }

        // PUT: api/Supervisor/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            Supervisor supervisor)
        {
            if (supervisor == null ||
                string.IsNullOrWhiteSpace(supervisor.Name) ||
                string.IsNullOrWhiteSpace(supervisor.Lastname) ||
                string.IsNullOrWhiteSpace(supervisor.Email))
            {
                return BadRequest(
                    "Name, Lastname and Email are required."
                );
            }

            var existing = await _supervisorRepository.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            existing.Name = supervisor.Name;
            existing.Lastname = supervisor.Lastname;
            existing.Email = supervisor.Email;
            existing.PhoneNumber = supervisor.PhoneNumber;
            existing.CompanyId = supervisor.CompanyId;
            existing.Position = supervisor.Position;
            existing.HireDate = supervisor.HireDate;
            existing.IsActive = supervisor.IsActive;

            await _supervisorRepository.UpdateAsync(existing);

            return NoContent();
        }

        // DELETE: api/Supervisor/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _supervisorRepository.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            await _supervisorRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}
