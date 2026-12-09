

using System.ComponentModel.DataAnnotations;
using GestordePasantiasEmpresariales.Application.Contract;
using GestordePasantiasEmpresariales.Application.Dtos.Internship;
using Microsoft.AspNetCore.Mvc;

namespace GestordePasantíasEmpresariales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InternshipController : ControllerBase
    {
        private readonly IInternshipService _internshipService;

        public InternshipController(
            IInternshipService internshipService)
        {
            _internshipService = internshipService;
        }

        // GET: api/Internship
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InternshipResponseDto>>> GetAll()
        {
            var internships = await _internshipService.GetAllAsync();

            return Ok(internships);
        }

        // GET: api/Internship/1
        [HttpGet("{id}")]
        public async Task<ActionResult<InternshipResponseDto>> GetById(int id)
        {
            try
            {
                var internship = await _internshipService.GetByIdAsync(id);

                if (internship == null)
                    return NotFound("La pasantía no existe.");

                return Ok(internship);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/Internship
        [HttpPost]
        public async Task<ActionResult<InternshipResponseDto>> Create(
            [FromBody] CreateInternshipDto dto)
        {
            try
            {
                var internship = await _internshipService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = internship.InternshipId },
                    internship);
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

        // PUT: api/Internship/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateInternshipDto dto)
        {
            try
            {
                var updated = await _internshipService.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound("La pasantía no existe.");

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

        // DELETE: api/Internship/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _internshipService.DeleteAsync(id);

                if (!deleted)
                    return NotFound("La pasantía no existe.");

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
