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
    public class TimeSlotRepository : ITimeSlotRepository
    {
        private readonly DoctorTimeSlotDAO _dao;
        public TimeSlotRepository(DoctorTimeSlotDAO dao) => _dao = dao;

        public Task<List<DoctorTimeSlot>> GetOpenByDateAsync(DateOnly date) => _dao.GetOpenByDateAsync(date);
        public Task<DoctorTimeSlot?> GetByIdAsync(long slotId) => _dao.GetByIdAsync(slotId);
        public Task<DoctorTimeSlot> CreateAsync(DoctorTimeSlot slot) => _dao.CreateAsync(slot);
        public Task<bool> UpdateStatusAsync(long slotId, SlotStatus status) => _dao.UpdateStatusAsync(slotId, status);
        public Task<bool> DeleteAsync(long slotId) => _dao.DeleteAsync(slotId);
        public Task MarkFulledIfNeededAsync(long slotId) => _dao.MarkFulledIfNeededAsync(slotId);
    }
}
