using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.DAO
{
    public class PatientProfileDAO
    {
        private readonly AppointmentBookingDbContext _db;
        public PatientProfileDAO(AppointmentBookingDbContext db) => _db = db;

        public Task<List<PatientProfile>> GetAllAsync() =>
            _db.PatientProfiles.Include(p => p.User).ToListAsync();

        public Task<PatientProfile?> GetAsync(int patientId) =>
            _db.PatientProfiles.Include(p => p.User).FirstOrDefaultAsync(p => p.PatientId == patientId);

        public async Task<PatientProfile> CreateAsync(PatientProfile profile)
        {
            _db.PatientProfiles.Add(profile);
            await _db.SaveChangesAsync();
            return profile;
        }

        public async Task<bool> UpdateAsync(PatientProfile profile)
        {
            var existingProfile = await _db.PatientProfiles.FindAsync(profile.PatientId);
            if (existingProfile == null) return false;
            
            // Update the tracked entity's properties only if new value is provided (not null/empty string)
            if (profile.DateOfBirth != null)
            {
                existingProfile.DateOfBirth = profile.DateOfBirth;
            }
            
            if (profile.Gender != null)
            {
                existingProfile.Gender = profile.Gender;
            }
            
            if (!string.IsNullOrWhiteSpace(profile.InsuranceNo))
            {
                existingProfile.InsuranceNo = profile.InsuranceNo;
            }
            else if (profile.InsuranceNo == "")
            {
                existingProfile.InsuranceNo = null;
            }
            
            if (!string.IsNullOrWhiteSpace(profile.Allergies))
            {
                existingProfile.Allergies = profile.Allergies;
            }
            else if (profile.Allergies == "")
            {
                existingProfile.Allergies = null;
            }
            
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
