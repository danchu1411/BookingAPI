using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;
using ApiServer.DTOs;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly AppointmentBookingDbContext _context;

        public AppointmentsController(IAppointmentService appointmentService, AppointmentBookingDbContext context)
        {
            _appointmentService = appointmentService;
            _context = context;
        }

        /// <summary>
        /// Get all appointments (OData enabled)
        /// </summary>
        [HttpGet("odata")]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        public IQueryable<Appointment> GetAppointmentsOData()
        {
            return _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Slot);
        }

        /// <summary>
        /// Get all appointments
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<AppointmentResponseDto>>> GetAllAppointments()
        {
            try
            {
                var appointments = await _appointmentService.GetAllAsync();
                var appointmentDtos = appointments.Select(MapToDto).ToList();
                return Ok(appointmentDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get appointment by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentResponseDto>> GetAppointment(long id)
        {
            try
            {
                var appointment = await _appointmentService.GetByIdAsync(id);
                if (appointment == null)
                    return NotFound(new { message = "Appointment not found" });

                return Ok(MapToDto(appointment));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get appointments by doctor
        /// </summary>
        [HttpGet("doctor/{doctorId}")]
        public async Task<ActionResult<List<AppointmentResponseDto>>> GetAppointmentsByDoctor(int doctorId)
        {
            try
            {
                var appointments = await _appointmentService.GetByDoctorAsync(doctorId);
                var appointmentDtos = appointments.Select(MapToDto).ToList();
                return Ok(appointmentDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get appointments by patient
        /// </summary>
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<List<AppointmentResponseDto>>> GetAppointmentsByPatient(int patientId)
        {
            try
            {
                var appointments = await _appointmentService.GetByPatientAsync(patientId);
                var appointmentDtos = appointments.Select(MapToDto).ToList();
                return Ok(appointmentDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Book new appointment
        /// </summary>
        [HttpPost("book")]
        public async Task<ActionResult<Appointment>> BookAppointment([FromBody] BookAppointmentRequest request)
        {
            try
            {
                var appointment = await _appointmentService.BookAsync(
                    request.PatientUserId, 
                    request.DoctorUserId, 
                    request.SlotId, 
                    request.Reason);

                return CreatedAtAction(nameof(GetAppointment), new { id = appointment.AppointmentId }, appointment);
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
        /// Update appointment
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<Appointment>> UpdateAppointment(long id, [FromBody] UpdateAppointmentRequest request)
        {
            try
            {
                var appointment = await _appointmentService.GetByIdAsync(id);
                if (appointment == null)
                    return NotFound(new { message = "Appointment not found" });

                appointment.Reason = request.Reason;
                appointment.Price = request.Price;
                appointment.PaymentStatus = request.PaymentStatus;

                var success = await _appointmentService.UpdateAsync(appointment);
                if (!success)
                    return BadRequest(new { message = "Failed to update appointment" });

                return Ok(appointment);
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
        /// Update appointment status only (Admin/Doctor)
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult<Appointment>> UpdateAppointmentStatus(long id, [FromBody] UpdateAppointmentStatusRequest request)
        {
            try
            {
                var appointment = await _appointmentService.GetByIdAsync(id);
                if (appointment == null)
                    return NotFound(new { message = "Appointment not found" });

                appointment.Status = request.Status;

                var success = await _appointmentService.UpdateAsync(appointment);
                if (!success)
                    return BadRequest(new { message = "Failed to update appointment status" });

                return Ok(appointment);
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
        /// Cancel appointment
        /// </summary>
        [HttpPost("{id}/cancel")]
        public async Task<ActionResult> CancelAppointment(long id, [FromBody] CancelAppointmentRequest request)
        {
            try
            {
                var success = await _appointmentService.CancelAppointmentAsync(id, request.UserId, request.Reason);
                if (!success)
                    return NotFound(new { message = "Appointment not found" });

                return Ok(new { message = "Appointment cancelled successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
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
        /// Confirm appointment (Doctor only)
        /// </summary>
        [HttpPost("{id}/confirm")]
        public async Task<ActionResult> ConfirmAppointment(long id, [FromBody] ConfirmAppointmentRequest request)
        {
            try
            {
                var success = await _appointmentService.ConfirmAppointmentAsync(id, request.DoctorId);
                if (!success)
                    return NotFound(new { message = "Appointment not found" });

                return Ok(new { message = "Appointment confirmed successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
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
        /// Complete appointment (Doctor only)
        /// </summary>
        [HttpPost("{id}/complete")]
        public async Task<ActionResult> CompleteAppointment(long id, [FromBody] CompleteAppointmentRequest request)
        {
            try
            {
                var success = await _appointmentService.CompleteAppointmentAsync(id, request.DoctorId);
                if (!success)
                    return NotFound(new { message = "Appointment not found" });

                return Ok(new { message = "Appointment completed successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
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
        /// Delete appointment
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAppointment(long id)
        {
            try
            {
                var success = await _appointmentService.DeleteAsync(id);
                if (!success)
                    return NotFound(new { message = "Appointment not found or cannot be deleted" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        private static AppointmentResponseDto MapToDto(Appointment appointment)
        {
            return new AppointmentResponseDto
            {
                AppointmentId = appointment.AppointmentId,
                PatientId = appointment.PatientId,
                PatientName = appointment.Patient?.User?.FullName ?? "Unknown",
                PatientEmail = appointment.Patient?.User?.Email ?? "Unknown",
                DoctorId = appointment.DoctorId,
                DoctorName = appointment.Doctor?.User?.FullName ?? "Unknown",
                DoctorEmail = appointment.Doctor?.User?.Email ?? "Unknown",
                SlotId = appointment.SlotId,
                SlotDate = appointment.Slot?.SlotDate ?? DateOnly.MinValue,
                StartTime = appointment.Slot?.StartTime ?? TimeOnly.MinValue,
                EndTime = appointment.Slot?.EndTime ?? TimeOnly.MinValue,
                Reason = appointment.Reason,
                Status = appointment.Status,
                PaymentStatus = appointment.PaymentStatus,
                Price = appointment.Price,
                CreatedAt = appointment.CreatedAt,
                UpdatedAt = appointment.UpdatedAt
            };
        }
    }

    public class BookAppointmentRequest
    {
        [Required]
        public int PatientUserId { get; set; }

        [Required]
        public int DoctorUserId { get; set; }

        [Required]
        public long SlotId { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }
    }

    public class UpdateAppointmentRequest
    {
        [MaxLength(500)]
        public string? Reason { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }

        public PaymentStatus PaymentStatus { get; set; }
    }

    public class CancelAppointmentRequest
    {
        [Required]
        public int UserId { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }
    }

    public class ConfirmAppointmentRequest
    {
        [Required]
        public int DoctorId { get; set; }
    }

    public class CompleteAppointmentRequest
    {
        [Required]
        public int DoctorId { get; set; }
    }

    public class UpdateAppointmentStatusRequest
    {
        [Required]
        [Range(0, 10, ErrorMessage = "Status must be between 0 and 10")]
        public AppointmentStatus Status { get; set; }
    }
}
