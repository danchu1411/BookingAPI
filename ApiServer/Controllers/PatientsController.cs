using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;
using System;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        /// <summary>
        /// Get all patients
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<PatientProfile>>> GetAllPatients()
        {
            try
            {
                var patients = await _patientService.GetAllAsync();
                return Ok(patients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get patient profile by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientProfile>> GetPatient(int id)
        {
            try
            {
                var patient = await _patientService.GetAsync(id);
                if (patient == null)
                    return NotFound(new { message = "Patient not found" });

                return Ok(patient);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Update patient profile
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<PatientProfile>> UpdatePatient(int id, [FromBody] UpdatePatientRequest? request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { message = "Request body is required" });
                    
                var patient = await _patientService.GetAsync(id);
                bool isNewProfile = patient == null;
                
                if (isNewProfile)
                {
                    // PatientProfile doesn't exist, create it
                    // First check if user exists
                    var userService = HttpContext.RequestServices.GetRequiredService<Services.Interfaces.IUserService>();
                    var user = await userService.GetByIdAsync(id);
                    if (user == null)
                        return NotFound(new { message = "User not found" });
                    
                    // Create new PatientProfile
                    patient = new PatientProfile
                    {
                        PatientId = id
                    };
                }

                // Parse DateOfBirth string to DateOnly if provided
                if (!string.IsNullOrWhiteSpace(request.DateOfBirth))
                {
                    if (DateOnly.TryParse(request.DateOfBirth, out DateOnly date))
                    {
                        patient.DateOfBirth = date;
                    }
                }
                else
                {
                    patient.DateOfBirth = null;
                }
                
                // Parse Gender string to Gender enum if provided
                if (!string.IsNullOrWhiteSpace(request.Gender))
                {
                    // Handle string values: "M", "F", "O" or integer strings "1", "2", "3"
                    if (request.Gender.ToUpper() == "M" || request.Gender == "1")
                        patient.Gender = Gender.M;
                    else if (request.Gender.ToUpper() == "F" || request.Gender == "2")
                        patient.Gender = Gender.F;
                    else if (request.Gender.ToUpper() == "O" || request.Gender == "3")
                        patient.Gender = Gender.O;
                }
                else
                {
                    patient.Gender = null;
                }
                
                patient.InsuranceNo = request.InsuranceNo;
                patient.Allergies = request.Allergies;

                if (isNewProfile)
                {
                    // Create new profile
                    patient = await _patientService.CreateAsync(patient);
                }
                else
                {
                    // Update existing profile
                    var success = await _patientService.UpdateAsync(patient);
                    if (!success)
                        return BadRequest(new { message = "Failed to update patient profile" });
                }

                return Ok(patient);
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
    }

    public class UpdatePatientRequest
    {
        public string? DateOfBirth { get; set; }  // Accept as string, parse manually

        public string? Gender { get; set; }  // Accept as string: "M", "F", "O", or "1", "2", "3"

        [MaxLength(50)]
        public string? InsuranceNo { get; set; }

        [MaxLength(300)]
        public string? Allergies { get; set; }
    }
}
