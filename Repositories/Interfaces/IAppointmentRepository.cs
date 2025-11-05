using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<List<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(long id);
        Task<List<Appointment>> GetByDoctorAsync(int doctorId);
        Task<List<Appointment>> GetByPatientAsync(int patientId);
        Task<bool> ExistsForPatientInSlotAsync(int patientId, long slotId);
        Task<Appointment> BookAsync(int patientId, int doctorId, long slotId, string? reason);
        Task<bool> UpdateAsync(Appointment appt);
        Task<bool> DeleteAsync(long id);
    }
}
