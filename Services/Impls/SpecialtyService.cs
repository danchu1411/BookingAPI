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
    public class SpecialtyService : ISpecialtyService
    {
        private readonly ISpecialtyRepository _specialties;

        public SpecialtyService(ISpecialtyRepository specialties)
        {
            _specialties = specialties;
        }

        public Task<List<Specialty>> GetAllAsync() => _specialties.GetAllAsync();
        public Task<Specialty?> GetByIdAsync(int id) => _specialties.GetByIdAsync(id);

        public async Task<Specialty> CreateAsync(Specialty specialty)
        {
            // Business validation
            if (string.IsNullOrWhiteSpace(specialty.SpecialtyName))
                throw new ArgumentException("Specialty name is required.");

            if (specialty.SpecialtyName.Length > 120)
                throw new ArgumentException("Specialty name cannot exceed 120 characters.");

            // Check for duplicate names (case-insensitive)
            var existingSpecialties = await _specialties.GetAllAsync();
            if (existingSpecialties.Any(s => s.SpecialtyName.Equals(specialty.SpecialtyName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Specialty with this name already exists.");

            return await _specialties.CreateAsync(specialty);
        }

        public async Task<bool> UpdateAsync(Specialty specialty)
        {
            // Business validation
            if (string.IsNullOrWhiteSpace(specialty.SpecialtyName))
                throw new ArgumentException("Specialty name is required.");

            if (specialty.SpecialtyName.Length > 120)
                throw new ArgumentException("Specialty name cannot exceed 120 characters.");

            // Check for duplicate names (case-insensitive) excluding current specialty
            var existingSpecialties = await _specialties.GetAllAsync();
            if (existingSpecialties.Any(s => s.SpecialtyId != specialty.SpecialtyId && 
                s.SpecialtyName.Equals(specialty.SpecialtyName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Specialty with this name already exists.");

            return await _specialties.UpdateAsync(specialty);
        }

        public Task<bool> DeleteAsync(int id) => _specialties.DeleteAsync(id);
    }
}
