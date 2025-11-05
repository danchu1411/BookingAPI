using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.DAO
{
    public class AppointmentDAO
    {
        private readonly AppointmentBookingDbContext _db;
        public AppointmentDAO(AppointmentBookingDbContext db) => _db = db;

        public Task<List<Appointment>> GetAllAsync() =>
            _db.Appointments
               .Include(a => a.Patient).ThenInclude(p => p.User)
               .Include(a => a.Doctor).ThenInclude(d => d.User)
               .Include(a => a.Slot)
               .OrderByDescending(a => a.CreatedAt)
               .ToListAsync();

        public Task<Appointment?> GetByIdAsync(long id) =>
            _db.Appointments
               .Include(a => a.Patient).ThenInclude(p => p.User)
               .Include(a => a.Doctor).ThenInclude(d => d.User)
               .Include(a => a.Slot)
               .FirstOrDefaultAsync(a => a.AppointmentId == id);

        public Task<List<Appointment>> GetByDoctorAsync(int doctorId) =>
            _db.Appointments
               .Include(a => a.Patient).ThenInclude(p => p.User)
               .Include(a => a.Slot)
               .Where(a => a.DoctorId == doctorId)
               .OrderBy(a => a.Slot.StartTime)
               .ToListAsync();

        public Task<List<Appointment>> GetByPatientAsync(int patientId) =>
            _db.Appointments
               .Include(a => a.Doctor).ThenInclude(d => d.User)
               .Include(a => a.Slot)
               .Where(a => a.PatientId == patientId)
               .OrderByDescending(a => a.CreatedAt)
               .ToListAsync();

        public Task<bool> ExistsForPatientInSlotAsync(int patientId, long slotId) =>
            _db.Appointments.AnyAsync(a => a.PatientId == patientId && a.SlotId == slotId);

        /// <summary>
        /// Đặt lịch với transaction: kiểm tra slot open + không trùng đặt; tự set Fulled khi đủ chỗ.
        /// </summary>
        public async Task<Appointment> BookAsync(int patientId, int doctorId, long slotId, string? reason)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);

            var slot = await _db.DoctorTimeSlots.FirstOrDefaultAsync(s => s.SlotId == slotId);
            if (slot is null) throw new InvalidOperationException("Slot not found.");
            if (slot.Status != SlotStatus.Open) throw new InvalidOperationException("Slot is not open.");
            if (slot.DoctorId != doctorId) throw new InvalidOperationException("Doctor mismatch for this slot.");

            if (await ExistsForPatientInSlotAsync(patientId, slotId))
                throw new InvalidOperationException("Patient already booked this slot.");

            var appt = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctorId,
                SlotId = slotId,
                Reason = reason,
                Status = AppointmentStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.Appointments.Add(appt);
            await _db.SaveChangesAsync();

            var count = await _db.Appointments.CountAsync(a => a.SlotId == slotId);
            if (count >= slot.Capacity && slot.Status != SlotStatus.Fulled)
            {
                slot.Status = SlotStatus.Fulled;
                await _db.SaveChangesAsync();
            }

            await tx.CommitAsync();
            return appt;
        }

        public async Task<bool> UpdateAsync(Appointment appt)
        {
            if (!await _db.Appointments.AnyAsync(a => a.AppointmentId == appt.AppointmentId)) return false;
            _db.Appointments.Update(appt);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var a = await _db.Appointments.FindAsync(id);
            if (a is null) return false;
            _db.Appointments.Remove(a);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
