using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.DAO
{
    public class SpecialtyDAO
    {
        private readonly AppointmentBookingDbContext _db;
        public SpecialtyDAO(AppointmentBookingDbContext db) => _db = db;

        public Task<List<Specialty>> GetAllAsync() =>
            _db.Specialties.OrderBy(s => s.SpecialtyName).ToListAsync();

        public Task<Specialty?> GetByIdAsync(int id) => _db.Specialties.FindAsync(id).AsTask();

        public async Task<Specialty> CreateAsync(Specialty s)
        {
            // Unique Name enforced at DB; có thể check trước để trả lỗi đẹp
            bool exists = await _db.Specialties.AnyAsync(x => x.SpecialtyName == s.SpecialtyName);
            if (exists) throw new InvalidOperationException("Specialty name already exists.");
            _db.Specialties.Add(s);
            await _db.SaveChangesAsync();
            return s;
        }

        public async Task<bool> UpdateAsync(Specialty s)
        {
            if (!await _db.Specialties.AnyAsync(x => x.SpecialtyId == s.SpecialtyId)) return false;
            _db.Specialties.Update(s);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            // Không xóa nếu có map bác sĩ
            var used = await _db.DoctorSpecialties.AnyAsync(x => x.SpecialtyId == id);
            if (used) return false;

            var s = await _db.Specialties.FindAsync(id);
            if (s is null) return false;
            _db.Specialties.Remove(s);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
