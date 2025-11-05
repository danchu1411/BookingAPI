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
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctors;
        private readonly IUserRepository _users;

        public DoctorService(IDoctorRepository doctors, IUserRepository users)
        {
            _doctors = doctors;
            _users = users;
        }

        public Task<List<DoctorProfile>> GetAllAsync() => _doctors.GetAllAsync();
        public Task<DoctorProfile?> GetByIdAsync(int doctorId) => _doctors.GetByIdAsync(doctorId);
        public Task<List<DoctorProfile>> GetByClinicAsync(int clinicId) => _doctors.GetByClinicAsync(clinicId);
        public Task<List<DoctorProfile>> GetBySpecialtyAsync(int specialtyId) => _doctors.GetBySpecialtyAsync(specialtyId);

        public async Task<DoctorProfile> CreateAsync(DoctorProfile doctor)
        {
            // Business validation
            var user = await _users.GetByIdAsync(doctor.DoctorId);
            if (user == null)
                throw new InvalidOperationException("User not found.");

            if (user.Role != UserRole.Doctor)
                throw new InvalidOperationException("User must have Doctor role to create doctor profile.");

            if (doctor.YearsOfExp.HasValue && (doctor.YearsOfExp < 0 || doctor.YearsOfExp > 50))
                throw new ArgumentException("Years of experience must be between 0 and 50.");

            if (!string.IsNullOrEmpty(doctor.Bio) && doctor.Bio.Length > 600)
                throw new ArgumentException("Bio cannot exceed 600 characters.");

            if (doctor.AvgRating < 0 || doctor.AvgRating > 5)
                throw new ArgumentException("Average rating must be between 0 and 5.");

            if (doctor.ReviewCount < 0)
                throw new ArgumentException("Review count cannot be negative.");

            return await _doctors.CreateAsync(doctor);
        }

        public async Task<bool> UpdateAsync(DoctorProfile doctor)
        {
            // Business validation
            if (doctor.YearsOfExp.HasValue && (doctor.YearsOfExp < 0 || doctor.YearsOfExp > 50))
                throw new ArgumentException("Years of experience must be between 0 and 50.");

            if (!string.IsNullOrEmpty(doctor.Bio) && doctor.Bio.Length > 600)
                throw new ArgumentException("Bio cannot exceed 600 characters.");

            if (doctor.AvgRating < 0 || doctor.AvgRating > 5)
                throw new ArgumentException("Average rating must be between 0 and 5.");

            if (doctor.ReviewCount < 0)
                throw new ArgumentException("Review count cannot be negative.");

            return await _doctors.UpdateAsync(doctor);
        }

        public Task<bool> DeleteAsync(int doctorId) => _doctors.DeleteAsync(doctorId);
    }
}
