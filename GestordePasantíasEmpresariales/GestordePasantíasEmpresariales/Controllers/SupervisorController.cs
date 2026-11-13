

using System.ComponentModel.DataAnnotations;
using GestordePasantiasEmpresariales.Application.Contract;
using GestordePasantiasEmpresariales.Application.Dtos.Supervisor;
using Microsoft.AspNetCore.Mvc;

namespace GestordePasantíasEmpresariales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupervisorController : ControllerBase
    {
        private readonly ISupervisorService _supervisorService;

        public SupervisorController(
            ISupervisorService supervisorService)
        {
            _supervisorService = supervisorService;
        }

        // GET: api/Supervisor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupervisorResponseDto>>> GetAll()
        {
            var supervisors = await _supervisorService.GetAllAsync();

            return Ok(supervisors);
        }

        // GET: api/Supervisor/1
        [HttpGet("{id}")]
        public async Task<ActionResult<SupervisorResponseDto>> GetById(int id)
        {
            try
            {
                var supervisor = await _supervisorService.GetByIdAsync(id);

                if (supervisor == null)
                    return NotFound("El supervisor no existe.");

                return Ok(supervisor);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/Supervisor
        [HttpPost]
        public async Task<ActionResult<SupervisorResponseDto>> Create(
            [FromBody] CreateSupervisorDto dto)
        {
            try
            {
                var supervisor = await _supervisorService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = supervisor.SupervisorId },
                    supervisor);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Supervisor/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSupervisorDto dto)
        {
            try
            {
                var updated = await _supervisorService.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound("El supervisor no existe.");

                return NoContent();
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Supervisor/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _supervisorService.DeleteAsync(id);

                if (!deleted)
                    return NotFound("El supervisor no existe.");

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
