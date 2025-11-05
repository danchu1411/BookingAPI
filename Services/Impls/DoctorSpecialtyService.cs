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
    public class DoctorSpecialtyService : IDoctorSpecialtyService
    {
        private readonly IDoctorSpecialtyRepository _doctorSpecialties;
        private readonly IDoctorRepository _doctors;
        private readonly ISpecialtyRepository _specialties;

        public DoctorSpecialtyService(IDoctorSpecialtyRepository doctorSpecialties, IDoctorRepository doctors, ISpecialtyRepository specialties)
        {
            _doctorSpecialties = doctorSpecialties;
            _doctors = doctors;
            _specialties = specialties;
        }

        public Task<List<DoctorSpecialty>> ListByDoctorAsync(int doctorId) => _doctorSpecialties.ListByDoctorAsync(doctorId);

        public async Task<bool> AddAsync(int doctorId, int specialtyId)
        {
            // Business validation
            var doctor = await _doctors.GetByIdAsync(doctorId);
            if (doctor == null)
                throw new InvalidOperationException("Doctor not found.");

            var specialty = await _specialties.GetByIdAsync(specialtyId);
            if (specialty == null)
                throw new InvalidOperationException("Specialty not found.");

            // Check if doctor already has this specialty
            var existingSpecialties = await _doctorSpecialties.ListByDoctorAsync(doctorId);
            if (existingSpecialties.Any(ds => ds.SpecialtyId == specialtyId))
                throw new InvalidOperationException("Doctor already has this specialty.");

            return await _doctorSpecialties.AddAsync(doctorId, specialtyId);
        }

        public async Task<bool> RemoveAsync(int doctorId, int specialtyId)
        {
            // Business validation
            var doctor = await _doctors.GetByIdAsync(doctorId);
            if (doctor == null)
                throw new InvalidOperationException("Doctor not found.");

            var specialty = await _specialties.GetByIdAsync(specialtyId);
            if (specialty == null)
                throw new InvalidOperationException("Specialty not found.");

            return await _doctorSpecialties.RemoveAsync(doctorId, specialtyId);
        }
    }
}
