using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        /// <summary>
        /// Get all doctors
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<DoctorProfile>>> GetAllDoctors()
        {
            try
            {
                var doctors = await _doctorService.GetAllAsync();
                return Ok(doctors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get doctor by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorProfile>> GetDoctor(int id)
        {
            try
            {
                var doctor = await _doctorService.GetByIdAsync(id);
                if (doctor == null)
                    return NotFound(new { message = "Doctor not found" });

                return Ok(doctor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get doctors by clinic
        /// </summary>
        [HttpGet("clinic/{clinicId}")]
        public async Task<ActionResult<List<DoctorProfile>>> GetDoctorsByClinic(int clinicId)
        {
            try
            {
                var doctors = await _doctorService.GetByClinicAsync(clinicId);
                return Ok(doctors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get doctors by specialty
        /// </summary>
        [HttpGet("specialty/{specialtyId}")]
        public async Task<ActionResult<List<DoctorProfile>>> GetDoctorsBySpecialty(int specialtyId)
        {
            try
            {
                var doctors = await _doctorService.GetBySpecialtyAsync(specialtyId);
                return Ok(doctors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create new doctor profile
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<DoctorProfile>> CreateDoctor([FromBody] CreateDoctorRequest request)
        {
            try
            {
                var doctor = new DoctorProfile
                {
                    DoctorId = request.DoctorId,
                    ClinicId = request.ClinicId,
                    YearsOfExp = request.YearsOfExp,
                    Bio = request.Bio,
                    AvgRating = request.AvgRating ?? 0m,
                    ReviewCount = request.ReviewCount ?? 0,
                    IsAccepting = request.IsAccepting ?? true
                };

                var createdDoctor = await _doctorService.CreateAsync(doctor);
                return CreatedAtAction(nameof(GetDoctor), new { id = createdDoctor.DoctorId }, createdDoctor);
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
        /// Update doctor profile
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<DoctorProfile>> UpdateDoctor(int id, [FromBody] UpdateDoctorRequest request)
        {
            try
            {
                var doctor = await _doctorService.GetByIdAsync(id);
                if (doctor == null)
                    return NotFound(new { message = "Doctor not found" });

                doctor.ClinicId = request.ClinicId;
                doctor.YearsOfExp = request.YearsOfExp;
                doctor.Bio = request.Bio;
                doctor.AvgRating = request.AvgRating;
                doctor.ReviewCount = request.ReviewCount;
                doctor.IsAccepting = request.IsAccepting;

                var success = await _doctorService.UpdateAsync(doctor);
                if (!success)
                    return BadRequest(new { message = "Failed to update doctor" });

                return Ok(doctor);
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
        /// Delete doctor profile
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDoctor(int id)
        {
            try
            {
                var success = await _doctorService.DeleteAsync(id);
                if (!success)
                {
                    // Kiểm tra tại sao không xóa được
                    var doctor = await _doctorService.GetByIdAsync(id);
                    if (doctor == null)
                        return NotFound(new { message = "Doctor not found" });

                    return BadRequest(new
                    {
                        message = "Cannot delete doctor",
                        reason = "Doctor has related data (specialties, appointments, time slots, or reviews). Please remove related data first."
                    });
                }

                return NoContent();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                return StatusCode(500, new
                {
                    message = "Database constraint violation",
                    error = "Cannot delete doctor due to foreign key constraints",
                    details = ex.InnerException?.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class CreateDoctorRequest
    {
        [Required]
        public int DoctorId { get; set; }

        public int? ClinicId { get; set; }

        [Range(0, 50)]
        public int? YearsOfExp { get; set; }

        [MaxLength(600)]
        public string? Bio { get; set; }

        [Range(0, 5)]
        public decimal? AvgRating { get; set; }

        [Range(0, int.MaxValue)]
        public int? ReviewCount { get; set; }

        public bool? IsAccepting { get; set; }
    }

    public class UpdateDoctorRequest
    {
        public int? ClinicId { get; set; }

        [Range(0, 50)]
        public int? YearsOfExp { get; set; }

        [MaxLength(600)]
        public string? Bio { get; set; }

        [Range(0, 5)]
        public decimal AvgRating { get; set; }

        [Range(0, int.MaxValue)]
        public int ReviewCount { get; set; }

        public bool IsAccepting { get; set; }
    }
}
