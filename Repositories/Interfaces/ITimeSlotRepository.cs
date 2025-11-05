using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface ITimeSlotRepository
    {
        Task<List<DoctorTimeSlot>> GetOpenByDateAsync(DateOnly date);
        Task<DoctorTimeSlot?> GetByIdAsync(long slotId);
        Task<DoctorTimeSlot> CreateAsync(DoctorTimeSlot slot);
        Task<bool> UpdateStatusAsync(long slotId, SlotStatus status);
        Task<bool> DeleteAsync(long slotId);
        Task MarkFulledIfNeededAsync(long slotId);
    }
}
