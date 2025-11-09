using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer;
using BusinessObjects.Models;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly AppointmentBookingDbContext _context;

        public AdminController(AppointmentBookingDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// System statistics for admin dashboard
        /// </summary>
        [HttpGet("Statistics")]
        public async Task<ActionResult<SystemStatisticsDto>> GetStatistics()
        {
            try
            {
                var doctorCount = await _context.DoctorProfiles.CountAsync();
                var patientCount = await _context.PatientProfiles.CountAsync();
                var totalAppointmentCount = await _context.Appointments.CountAsync();
                var pendingAppointmentCount = await _context.Appointments.CountAsync(a => a.Status == AppointmentStatus.Pending);
                var confirmedAppointmentCount = await _context.Appointments.CountAsync(a => a.Status == AppointmentStatus.Confirmed);
                var completedAppointmentCount = await _context.Appointments.CountAsync(a => a.Status == AppointmentStatus.Completed);
                var cancelledAppointmentCount = await _context.Appointments.CountAsync(a => a.Status == AppointmentStatus.Cancelled);
                var clinicCount = await _context.Clinics.CountAsync();
                var specialtyCount = await _context.Specialties.CountAsync();

                var dto = new SystemStatisticsDto
                {
                    DoctorCount = doctorCount,
                    PatientCount = patientCount,
                    TotalAppointmentCount = totalAppointmentCount,
                    PendingAppointmentCount = pendingAppointmentCount,
                    ConfirmedAppointmentCount = confirmedAppointmentCount,
                    CompletedAppointmentCount = completedAppointmentCount,
                    CancelledAppointmentCount = cancelledAppointmentCount,
                    ClinicCount = clinicCount,
                    SpecialtyCount = specialtyCount
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class SystemStatisticsDto
    {
        public int DoctorCount { get; set; }
        public int PatientCount { get; set; }
        public int TotalAppointmentCount { get; set; }
        public int PendingAppointmentCount { get; set; }
        public int ConfirmedAppointmentCount { get; set; }
        public int CompletedAppointmentCount { get; set; }
        public int CancelledAppointmentCount { get; set; }
        public int ClinicCount { get; set; }
        public int SpecialtyCount { get; set; }
    }
}