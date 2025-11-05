using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        /// <summary>
        /// Get doctor statistics
        /// </summary>
        [HttpGet("doctors")]
        public async Task<ActionResult<List<DoctorStats>>> GetDoctorStats(
            [FromQuery] int? doctorId = null,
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

                var stats = await _reportService.GetDoctorStatsAsync(doctorId, from, to);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get clinic statistics
        /// </summary>
        [HttpGet("clinics")]
        public async Task<ActionResult<List<ClinicStats>>> GetClinicStats(
            [FromQuery] int? clinicId = null,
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

                var stats = await _reportService.GetClinicStatsAsync(clinicId, from, to);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get appointment status counts
        /// </summary>
        [HttpGet("appointments/status-counts")]
        public async Task<ActionResult<Dictionary<AppointmentStatus, int>>> GetAppointmentStatusCounts(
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

                var counts = await _reportService.GetAppointmentStatusCountsAsync(from, to);
                return Ok(counts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get payment status counts
        /// </summary>
        [HttpGet("payments/status-counts")]
        public async Task<ActionResult<Dictionary<PaymentStatus, int>>> GetPaymentStatusCounts(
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

                var counts = await _reportService.GetPaymentStatusCountsAsync(from, to);
                return Ok(counts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }
}
