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
    public class TimeSlotService : ITimeSlotService
    {
        private readonly ITimeSlotRepository _timeSlots;

        public TimeSlotService(ITimeSlotRepository timeSlots)
        {
            _timeSlots = timeSlots;
        }

        public Task<List<DoctorTimeSlot>> GetOpenByDateAsync(DateOnly date) => _timeSlots.GetOpenByDateAsync(date);
        public Task<DoctorTimeSlot?> GetByIdAsync(long slotId) => _timeSlots.GetByIdAsync(slotId);

        public async Task<DoctorTimeSlot> CreateAsync(DoctorTimeSlot slot)
        {
            // Business validation
            if (slot.StartTime >= slot.EndTime)
                throw new ArgumentException("Start time must be before end time.");

            if (slot.SlotDate < DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Cannot create time slots for past dates.");

            if (slot.Capacity < 1 || slot.Capacity > 10)
                throw new ArgumentException("Capacity must be between 1 and 10.");

            // Check for overlapping slots for the same doctor on the same date
            var existingSlots = await _timeSlots.GetOpenByDateAsync(slot.SlotDate);
            var doctorSlots = existingSlots.Where(s => s.DoctorId == slot.DoctorId).ToList();
            
            foreach (var existingSlot in doctorSlots)
            {
                if (IsTimeOverlapping(slot.StartTime, slot.EndTime, existingSlot.StartTime, existingSlot.EndTime))
                    throw new InvalidOperationException("Time slot overlaps with existing slot for this doctor.");
            }

            return await _timeSlots.CreateAsync(slot);
        }

        public Task<bool> UpdateStatusAsync(long slotId, SlotStatus status) => _timeSlots.UpdateStatusAsync(slotId, status);
        public Task<bool> DeleteAsync(long slotId) => _timeSlots.DeleteAsync(slotId);
        public Task MarkFulledIfNeededAsync(long slotId) => _timeSlots.MarkFulledIfNeededAsync(slotId);

        private static bool IsTimeOverlapping(TimeOnly start1, TimeOnly end1, TimeOnly start2, TimeOnly end2)
        {
            return start1 < end2 && start2 < end1;
        }
    }
}
