using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public class DoctorStats
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = null!;
        public int TotalAppointments { get; set; }
        public int CompletedAppointments { get; set; }
        public int CancelledAppointments { get; set; }
        public decimal AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class ClinicStats
    {
        public int ClinicId { get; set; }
        public string ClinicName { get; set; } = null!;
        public int TotalDoctors { get; set; }
        public int TotalAppointments { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public interface IReportService
    {
        Task<List<DoctorStats>> GetDoctorStatsAsync(int? doctorId = null, DateOnly? fromDate = null, DateOnly? toDate = null);
        Task<List<ClinicStats>> GetClinicStatsAsync(int? clinicId = null, DateOnly? fromDate = null, DateOnly? toDate = null);
        Task<Dictionary<AppointmentStatus, int>> GetAppointmentStatusCountsAsync(DateOnly? fromDate = null, DateOnly? toDate = null);
        Task<Dictionary<PaymentStatus, int>> GetPaymentStatusCountsAsync(DateOnly? fromDate = null, DateOnly? toDate = null);
    }
}
