using BusinessObjects.Models;
using Repositories.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Impls
{
    public class ReportService : IReportService
    {
        private readonly IAppointmentRepository _appointments;
        private readonly IDoctorRepository _doctors;
        private readonly IClinicRepository _clinics;

        public ReportService(IAppointmentRepository appointments, IDoctorRepository doctors, IClinicRepository clinics)
        {
            _appointments = appointments;
            _doctors = doctors;
            _clinics = clinics;
        }

        public async Task<List<DoctorStats>> GetDoctorStatsAsync(int? doctorId = null, DateOnly? fromDate = null, DateOnly? toDate = null)
        {
            var appointments = await _appointments.GetAllAsync();
            var doctors = await _doctors.GetAllAsync();

            var query = appointments.AsQueryable();

            if (doctorId.HasValue)
            {
                query = query.Where(a => a.DoctorId == doctorId.Value);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate <= toDate.Value);
            }

            var appointmentGroups = query.GroupBy(a => a.DoctorId).ToList();

            var stats = new List<DoctorStats>();

            foreach (var group in appointmentGroups)
            {
                var doctor = doctors.FirstOrDefault(d => d.DoctorId == group.Key);
                if (doctor == null) continue;

                var doctorAppointments = group.ToList();
                var completedAppointments = doctorAppointments.Count(a => a.Status == AppointmentStatus.Completed);
                var cancelledAppointments = doctorAppointments.Count(a => a.Status == AppointmentStatus.Cancelled);
                var totalRevenue = doctorAppointments.Where(a => a.PaymentStatus == PaymentStatus.Paid).Sum(a => a.Price ?? 0);

                stats.Add(new DoctorStats
                {
                    DoctorId = doctor.DoctorId,
                    DoctorName = doctor.User.FullName,
                    TotalAppointments = doctorAppointments.Count,
                    CompletedAppointments = completedAppointments,
                    CancelledAppointments = cancelledAppointments,
                    AverageRating = doctor.AvgRating,
                    TotalReviews = doctor.ReviewCount,
                    TotalRevenue = totalRevenue
                });
            }

            return stats;
        }

        public async Task<List<ClinicStats>> GetClinicStatsAsync(int? clinicId = null, DateOnly? fromDate = null, DateOnly? toDate = null)
        {
            var appointments = await _appointments.GetAllAsync();
            var doctors = await _doctors.GetAllAsync();
            var clinics = await _clinics.GetAllAsync();

            var query = appointments.AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate <= toDate.Value);
            }

            var clinicStats = new List<ClinicStats>();

            foreach (var clinic in clinics)
            {
                if (clinicId.HasValue && clinic.ClinicId != clinicId.Value)
                    continue;

                var clinicDoctors = doctors.Where(d => d.ClinicId == clinic.ClinicId).ToList();
                var clinicAppointments = query.Where(a => clinicDoctors.Any(d => d.DoctorId == a.DoctorId)).ToList();
                var totalRevenue = clinicAppointments.Where(a => a.PaymentStatus == PaymentStatus.Paid).Sum(a => a.Price ?? 0);

                clinicStats.Add(new ClinicStats
                {
                    ClinicId = clinic.ClinicId,
                    ClinicName = clinic.ClinicName,
                    TotalDoctors = clinicDoctors.Count,
                    TotalAppointments = clinicAppointments.Count,
                    TotalRevenue = totalRevenue
                });
            }

            return clinicStats;
        }

        public async Task<Dictionary<AppointmentStatus, int>> GetAppointmentStatusCountsAsync(DateOnly? fromDate = null, DateOnly? toDate = null)
        {
            var appointments = await _appointments.GetAllAsync();
            var query = appointments.AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate <= toDate.Value);
            }

            return query.GroupBy(a => a.Status)
                       .ToDictionary(g => g.Key, g => g.Count());
        }

        public async Task<Dictionary<PaymentStatus, int>> GetPaymentStatusCountsAsync(DateOnly? fromDate = null, DateOnly? toDate = null)
        {
            var appointments = await _appointments.GetAllAsync();
            var query = appointments.AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate <= toDate.Value);
            }

            return query.GroupBy(a => a.PaymentStatus)
                       .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
