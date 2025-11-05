using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.DAO
{
    public class DoctorSpecialtyDAO
    {
        private readonly AppointmentBookingDbContext _db;
        public DoctorSpecialtyDAO(AppointmentBookingDbContext db) => _db = db;

        public Task<List<DoctorSpecialty>> ListByDoctorAsync(int doctorId) =>
            _db.DoctorSpecialties
               .Include(ds => ds.Specialty)
               .Where(ds => ds.DoctorId == doctorId)
               .ToListAsync();

        public async Task<bool> AddAsync(int doctorId, int specialtyId)
        {
            if (await _db.DoctorSpecialties.AnyAsync(x => x.DoctorId == doctorId && x.SpecialtyId == specialtyId))
                return true;
            _db.DoctorSpecialties.Add(new DoctorSpecialty { DoctorId = doctorId, SpecialtyId = specialtyId });
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveAsync(int doctorId, int specialtyId)
        {
            var ds = await _db.DoctorSpecialties.FirstOrDefaultAsync(x => x.DoctorId == doctorId && x.SpecialtyId == specialtyId);
            if (ds is null) return false;
            _db.DoctorSpecialties.Remove(ds);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
