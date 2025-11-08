using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorSpecialtiesController : ControllerBase
    {
        private readonly IDoctorSpecialtyService _doctorSpecialtyService;

        public DoctorSpecialtiesController(IDoctorSpecialtyService doctorSpecialtyService)
        {
            _doctorSpecialtyService = doctorSpecialtyService;
        }

        /// <summary>
        /// Get specialties by doctor
        /// </summary>
        [HttpGet("doctor/{doctorId}")]
        public async Task<ActionResult<List<DoctorSpecialty>>> GetSpecialtiesByDoctor(int doctorId)
        {
            try
            {
                var specialties = await _doctorSpecialtyService.ListByDoctorAsync(doctorId);
                return Ok(specialties);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Add specialty to doctor
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> AddSpecialtyToDoctor([FromBody] AddSpecialtyRequest request)
        {
            try
            {
                var success = await _doctorSpecialtyService.AddAsync(request.DoctorId, request.SpecialtyId);
                if (!success)
                    return BadRequest(new { message = "Failed to add specialty to doctor" });

                return Ok(new { message = "Specialty added to doctor successfully" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Remove specialty from doctor (body-based)
        /// </summary>
        [HttpDelete]
        public async Task<ActionResult> RemoveSpecialtyFromDoctor([FromBody] RemoveSpecialtyRequest request)
        {
            try
            {
                var success = await _doctorSpecialtyService.RemoveAsync(request.DoctorId, request.SpecialtyId);
                if (!success)
                    return NotFound(new { message = "Doctor-specialty relationship not found" });

                return Ok(new { message = "Specialty removed from doctor successfully" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Remove specialty from doctor (RESTful route)
        /// </summary>
        [HttpDelete("{doctorId}/{specialtyId}")]
        public async Task<ActionResult> RemoveSpecialtyFromDoctorByRoute(int doctorId, int specialtyId)
        {
            try
            {
                var success = await _doctorSpecialtyService.RemoveAsync(doctorId, specialtyId);
                if (!success)
                    return NotFound(new { message = "Doctor-specialty relationship not found" });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class AddSpecialtyRequest
    {
        [Required]
        public int DoctorId { get; set; }

        [Required]
        public int SpecialtyId { get; set; }
    }

    public class RemoveSpecialtyRequest
    {
        [Required]
        public int DoctorId { get; set; }

        [Required]
        public int SpecialtyId { get; set; }
    }
}
