using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpecialtiesController : ControllerBase
    {
        private readonly ISpecialtyService _specialtyService;

        public SpecialtiesController(ISpecialtyService specialtyService)
        {
            _specialtyService = specialtyService;
        }

        /// <summary>
        /// Get all specialties
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<Specialty>>> GetAllSpecialties()
        {
            try
            {
                var specialties = await _specialtyService.GetAllAsync();
                return Ok(specialties);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get specialty by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Specialty>> GetSpecialty(int id)
        {
            try
            {
                var specialty = await _specialtyService.GetByIdAsync(id);
                if (specialty == null)
                    return NotFound(new { message = "Specialty not found" });

                return Ok(specialty);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create new specialty
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Specialty>> CreateSpecialty([FromBody] CreateSpecialtyRequest request)
        {
            try
            {
                var specialty = new Specialty
                {
                    SpecialtyName = request.SpecialtyName
                };

                var createdSpecialty = await _specialtyService.CreateAsync(specialty);
                return CreatedAtAction(nameof(GetSpecialty), new { id = createdSpecialty.SpecialtyId }, createdSpecialty);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Update specialty
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<Specialty>> UpdateSpecialty(int id, [FromBody] UpdateSpecialtyRequest request)
        {
            try
            {
                var specialty = await _specialtyService.GetByIdAsync(id);
                if (specialty == null)
                    return NotFound(new { message = "Specialty not found" });

                specialty.SpecialtyName = request.SpecialtyName;

                var success = await _specialtyService.UpdateAsync(specialty);
                if (!success)
                    return BadRequest(new { message = "Failed to update specialty" });

                return Ok(specialty);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete specialty
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSpecialty(int id)
        {
            try
            {
                var success = await _specialtyService.DeleteAsync(id);
                if (!success)
                    return NotFound(new { message = "Specialty not found or cannot be deleted" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class CreateSpecialtyRequest
    {
        [Required]
        [MaxLength(120)]
        public string SpecialtyName { get; set; } = null!;
    }

    public class UpdateSpecialtyRequest
    {
        [Required]
        [MaxLength(120)]
        public string SpecialtyName { get; set; } = null!;
    }
}
