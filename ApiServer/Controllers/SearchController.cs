using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        /// <summary>
        /// Search doctors with filters
        /// </summary>
        [HttpGet("doctors")]
        public async Task<ActionResult<List<DoctorProfile>>> SearchDoctors(
            [FromQuery] string? name = null,
            [FromQuery] int? specialtyId = null,
            [FromQuery] int? clinicId = null,
            [FromQuery] decimal? minRating = null)
        {
            try
            {
                var doctors = await _searchService.SearchDoctorsAsync(name, specialtyId, clinicId, minRating);
                return Ok(doctors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Search appointments with filters
        /// </summary>
        [HttpGet("appointments")]
        public async Task<ActionResult<List<Appointment>>> SearchAppointments(
            [FromQuery] int? patientId = null,
            [FromQuery] int? doctorId = null,
            [FromQuery] AppointmentStatus? status = null,
            [FromQuery] string? fromDate = null,
            [FromQuery] string? toDate = null)
        {
            try
            {
                DateOnly? from = null;
                DateOnly? to = null;

                if (!string.IsNullOrEmpty(fromDate) && DateOnly.TryParse(fromDate, out var fromParsed))
                    from = fromParsed;

                if (!string.IsNullOrEmpty(toDate) && DateOnly.TryParse(toDate, out var toParsed))
                    to = toParsed;

                var appointments = await _searchService.SearchAppointmentsAsync(patientId, doctorId, status, from, to);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Search clinics with filters
        /// </summary>
        [HttpGet("clinics")]
        public async Task<ActionResult<List<Clinic>>> SearchClinics(
            [FromQuery] string? name = null,
            [FromQuery] bool? isActive = null)
        {
            try
            {
                var clinics = await _searchService.SearchClinicsAsync(name, isActive);
                return Ok(clinics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }
}
