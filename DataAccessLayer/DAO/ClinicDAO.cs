using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.DAO
{
    public class ClinicDAO
    {
        private readonly AppointmentBookingDbContext _db;
        public ClinicDAO(AppointmentBookingDbContext db) => _db = db;

        public Task<List<Clinic>> GetAllAsync(bool onlyActive = true) =>
            _db.Clinics.Where(c => !onlyActive || c.IsActive)
                .OrderBy(c => c.ClinicName)
                .ToListAsync();

        public Task<Clinic?> GetByIdAsync(int id) => _db.Clinics.FindAsync(id).AsTask();

        public async Task<Clinic> CreateAsync(Clinic c)
        {
            _db.Clinics.Add(c);
            await _db.SaveChangesAsync();
            return c;
        }

        public async Task<bool> UpdateAsync(Clinic c)
        {
            if (!await _db.Clinics.AnyAsync(x => x.ClinicId == c.ClinicId)) return false;
            _db.Clinics.Update(c);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleActiveAsync(int clinicId, bool active)
        {
            var c = await _db.Clinics.FindAsync(clinicId);
            if (c is null) return false;
            c.IsActive = active;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int clinicId)
        {
            // Không xóa nếu đang có bác sĩ thuộc clinic
            var used = await _db.DoctorProfiles.AnyAsync(d => d.ClinicId == clinicId);
            if (used) return false;

            var c = await _db.Clinics.FindAsync(clinicId);
            if (c is null) return false;

            _db.Clinics.Remove(c);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
