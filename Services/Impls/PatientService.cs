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
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patients;

        public PatientService(IPatientRepository patients)
        {
            _patients = patients;
        }

        public Task<List<PatientProfile>> GetAllAsync() => _patients.GetAllAsync();

        public Task<PatientProfile?> GetAsync(int patientId) => _patients.GetAsync(patientId);

        public async Task<PatientProfile> CreateAsync(PatientProfile profile)
        {
            // Business validation
            if (profile.DateOfBirth.HasValue && profile.DateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Date of birth cannot be in the future.");

            if (profile.DateOfBirth.HasValue && profile.DateOfBirth.Value < DateOnly.FromDateTime(DateTime.Today.AddYears(-150)))
                throw new ArgumentException("Date of birth is not valid.");

            if (!string.IsNullOrEmpty(profile.InsuranceNo) && profile.InsuranceNo.Length > 50)
                throw new ArgumentException("Insurance number cannot exceed 50 characters.");

            if (!string.IsNullOrEmpty(profile.Allergies) && profile.Allergies.Length > 300)
                throw new ArgumentException("Allergies information cannot exceed 300 characters.");

            return await _patients.CreateAsync(profile);
        }

        public async Task<bool> UpdateAsync(PatientProfile profile)
        {
            // Business validation
            if (profile.DateOfBirth.HasValue && profile.DateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Date of birth cannot be in the future.");

            if (profile.DateOfBirth.HasValue && profile.DateOfBirth.Value < DateOnly.FromDateTime(DateTime.Today.AddYears(-150)))
                throw new ArgumentException("Date of birth is not valid.");

            if (!string.IsNullOrEmpty(profile.InsuranceNo) && profile.InsuranceNo.Length > 50)
                throw new ArgumentException("Insurance number cannot exceed 50 characters.");

            if (!string.IsNullOrEmpty(profile.Allergies) && profile.Allergies.Length > 300)
                throw new ArgumentException("Allergies information cannot exceed 300 characters.");

            return await _patients.UpdateAsync(profile);
        }
    }
}
