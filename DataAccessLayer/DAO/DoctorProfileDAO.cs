using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.DAO
{
    public class DoctorProfileDAO
    {
        private readonly AppointmentBookingDbContext _db;
        public DoctorProfileDAO(AppointmentBookingDbContext db) => _db = db;

        public Task<List<DoctorProfile>> GetAllAsync() =>
                _db.DoctorProfiles
                    .Include(d => d.User)
                    .Include(d => d.Clinic)
                    .Include(d => d.DoctorSpecialties).ThenInclude(ds => ds.Specialty)
                    .AsNoTracking()
                    .OrderBy(d => d.User.FullName)
                    .ToListAsync();

        public Task<DoctorProfile?> GetByIdAsync(int doctorId) =>
            _db.DoctorProfiles
               .Include(d => d.User)
               .Include(d => d.Clinic)
               .Include(d => d.DoctorSpecialties).ThenInclude(ds => ds.Specialty)
               .Include(d => d.TimeSlots)
               .FirstOrDefaultAsync(d => d.DoctorId == doctorId);

        public Task<List<DoctorProfile>> GetByClinicAsync(int clinicId) =>
                _db.DoctorProfiles
                    .Include(d => d.User)
                    .Include(d => d.DoctorSpecialties).ThenInclude(ds => ds.Specialty)
                    .Where(d => d.ClinicId == clinicId)
                    .AsNoTracking()
                    .ToListAsync();

        public Task<List<DoctorProfile>> GetBySpecialtyAsync(int specialtyId) =>
                _db.DoctorProfiles
                    .Where(d => d.DoctorSpecialties.Any(ds => ds.SpecialtyId == specialtyId))
                    .Include(d => d.User)
                    .Include(d => d.Clinic)
                    .Include(d => d.DoctorSpecialties).ThenInclude(ds => ds.Specialty)
                    .AsNoTracking()
                    .ToListAsync();

        public async Task<DoctorProfile> CreateAsync(DoctorProfile doc)
        {
            _db.DoctorProfiles.Add(doc);
            await _db.SaveChangesAsync();
            return doc;
        }

        public async Task<bool> UpdateAsync(DoctorProfile doc)
        {
            if (!await _db.DoctorProfiles.AnyAsync(d => d.DoctorId == doc.DoctorId)) return false;
            _db.DoctorProfiles.Update(doc);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int doctorId)
        {
            // Không xoá nếu có dữ liệu liên quan
            if (await _db.DoctorSpecialties.AnyAsync(ds => ds.DoctorId == doctorId)) return false;
            if (await _db.DoctorTimeSlots.AnyAsync(s => s.DoctorId == doctorId)) return false;
            if (await _db.Appointments.AnyAsync(a => a.DoctorId == doctorId)) return false;
            if (await _db.Reviews.AnyAsync(r => r.DoctorId == doctorId)) return false;

            var d = await _db.DoctorProfiles.FindAsync(doctorId);
            if (d is null) return false;
            _db.DoctorProfiles.Remove(d);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
