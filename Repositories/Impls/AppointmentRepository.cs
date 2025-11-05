using BusinessObjects.Models;
using DataAccessLayer.DAO;
using Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Impls
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly AppointmentDAO _dao;
        public AppointmentRepository(AppointmentDAO dao) => _dao = dao;

        public Task<List<Appointment>> GetAllAsync() => _dao.GetAllAsync();
        public Task<Appointment?> GetByIdAsync(long id) => _dao.GetByIdAsync(id);
        public Task<List<Appointment>> GetByDoctorAsync(int doctorId) => _dao.GetByDoctorAsync(doctorId);
        public Task<List<Appointment>> GetByPatientAsync(int patientId) => _dao.GetByPatientAsync(patientId);
        public Task<bool> ExistsForPatientInSlotAsync(int patientId, long slotId) => _dao.ExistsForPatientInSlotAsync(patientId, slotId);
        public Task<Appointment> BookAsync(int patientId, int doctorId, long slotId, string? reason) => _dao.BookAsync(patientId, doctorId, slotId, reason);
        public Task<bool> UpdateAsync(Appointment appt) => _dao.UpdateAsync(appt);
        public Task<bool> DeleteAsync(long id) => _dao.DeleteAsync(id);
    }
}
