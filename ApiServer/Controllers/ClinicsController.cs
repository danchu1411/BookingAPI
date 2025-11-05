using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        /// <summary>
        /// Get all clinics
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<Clinic>>> GetAllClinics([FromQuery] bool onlyActive = true)
        {
            try
            {
                var clinics = await _clinicService.GetAllAsync(onlyActive);
                return Ok(clinics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get clinic by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Clinic>> GetClinic(int id)
        {
            try
            {
                var clinic = await _clinicService.GetByIdAsync(id);
                if (clinic == null)
                    return NotFound(new { message = "Clinic not found" });

                return Ok(clinic);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create new clinic
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Clinic>> CreateClinic([FromBody] CreateClinicRequest request)
        {
            try
            {
                var clinic = new Clinic
                {
                    ClinicName = request.ClinicName,
                    Address = request.Address,
                    Phone = request.Phone,
                    IsActive = request.IsActive ?? true
                };

                var createdClinic = await _clinicService.CreateAsync(clinic);
                return CreatedAtAction(nameof(GetClinic), new { id = createdClinic.ClinicId }, createdClinic);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Update clinic
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<Clinic>> UpdateClinic(int id, [FromBody] UpdateClinicRequest request)
        {
            try
            {
                var clinic = await _clinicService.GetByIdAsync(id);
                if (clinic == null)
                    return NotFound(new { message = "Clinic not found" });

                clinic.ClinicName = request.ClinicName;
                clinic.Address = request.Address;
                clinic.Phone = request.Phone;
                clinic.IsActive = request.IsActive;

                var success = await _clinicService.UpdateAsync(clinic);
                if (!success)
                    return BadRequest(new { message = "Failed to update clinic" });

                return Ok(clinic);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Toggle clinic active status
        /// </summary>
        [HttpPatch("{id}/toggle-active")]
        public async Task<ActionResult> ToggleClinicActive(int id, [FromBody] ToggleActiveRequest request)
        {
            try
            {
                var success = await _clinicService.ToggleActiveAsync(id, request.IsActive);
                if (!success)
                    return NotFound(new { message = "Clinic not found" });

                return Ok(new { message = $"Clinic {(request.IsActive ? "activated" : "deactivated")} successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete clinic
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteClinic(int id)
        {
            try
            {
                var success = await _clinicService.DeleteAsync(id);
                if (!success)
                    return NotFound(new { message = "Clinic not found or cannot be deleted" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class CreateClinicRequest
    {
        [Required]
        [MaxLength(150)]
        public string ClinicName { get; set; } = null!;

        [MaxLength(300)]
        public string? Address { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        public bool? IsActive { get; set; }
    }

    public class UpdateClinicRequest
    {
        [Required]
        [MaxLength(150)]
        public string ClinicName { get; set; } = null!;

        [MaxLength(300)]
        public string? Address { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        public bool IsActive { get; set; }
    }

    public class ToggleActiveRequest
    {
        public bool IsActive { get; set; }
    }
}
