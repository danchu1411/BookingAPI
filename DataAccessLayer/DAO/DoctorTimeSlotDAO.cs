using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.DAO
{
    public class DoctorTimeSlotDAO
    {
        private readonly AppointmentBookingDbContext _db;
        public DoctorTimeSlotDAO(AppointmentBookingDbContext db) => _db = db;

        public Task<List<DoctorTimeSlot>> GetOpenByDateAsync(DateOnly date) =>
            _db.DoctorTimeSlots
               .Include(s => s.Doctor).ThenInclude(d => d.User)
               .Include(s => s.Doctor).ThenInclude(d => d.Clinic)
               .Where(s => s.SlotDate == date && s.Status == SlotStatus.Open)
               .OrderBy(s => s.StartTime)
               .ToListAsync();

        public Task<DoctorTimeSlot?> GetByIdAsync(long slotId) =>
            _db.DoctorTimeSlots.FirstOrDefaultAsync(s => s.SlotId == slotId);

        public async Task<DoctorTimeSlot> CreateAsync(DoctorTimeSlot slot)
        {
            _db.DoctorTimeSlots.Add(slot);
            await _db.SaveChangesAsync();
            return slot;
        }

        public async Task<bool> UpdateStatusAsync(long slotId, SlotStatus status)
        {
            var s = await _db.DoctorTimeSlots.FindAsync(slotId);
            if (s is null) return false;
            s.Status = status;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(long slotId)
        {
            // Chỉ xóa khi không có appointment tham chiếu
            var used = await _db.Appointments.AnyAsync(a => a.SlotId == slotId);
            if (used) return false;

            var s = await _db.DoctorTimeSlots.FindAsync(slotId);
            if (s is null) return false;
            _db.DoctorTimeSlots.Remove(s);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task MarkFulledIfNeededAsync(long slotId)
        {
            var slot = await _db.DoctorTimeSlots.FirstOrDefaultAsync(s => s.SlotId == slotId);
            if (slot is null) return;
            var count = await _db.Appointments.CountAsync(a => a.SlotId == slotId);
            if (count >= slot.Capacity && slot.Status != SlotStatus.Fulled)
            {
                slot.Status = SlotStatus.Fulled;
                await _db.SaveChangesAsync();
            }
        }
    }
}
