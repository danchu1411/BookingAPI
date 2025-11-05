using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(long id);
        Task<List<Appointment>> GetByDoctorAsync(int doctorId);
        Task<List<Appointment>> GetByPatientAsync(int patientId);

        /// <summary>
        /// Nghiệp vụ đặt lịch: kiểm tra role và ủy quyền cho repo (DAO có transaction).
        /// </summary>
        Task<Appointment> BookAsync(int patientUserId, int doctorUserId, long slotId, string? reason);

        Task<bool> UpdateAsync(Appointment appt);
        Task<bool> DeleteAsync(long id);

        // Additional appointment management methods
        Task<bool> CancelAppointmentAsync(long appointmentId, int userId, string? reason = null);
        Task<bool> ConfirmAppointmentAsync(long appointmentId, int doctorId);
        Task<bool> CompleteAppointmentAsync(long appointmentId, int doctorId);
    }
}
