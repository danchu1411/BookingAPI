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
    public class ClinicService : IClinicService
    {
        private readonly IClinicRepository _clinics;

        public ClinicService(IClinicRepository clinics)
        {
            _clinics = clinics;
        }

        public Task<List<Clinic>> GetAllAsync(bool onlyActive = true) => _clinics.GetAllAsync(onlyActive);
        public Task<Clinic?> GetByIdAsync(int id) => _clinics.GetByIdAsync(id);

        public async Task<Clinic> CreateAsync(Clinic clinic)
        {
            // Business validation
            if (string.IsNullOrWhiteSpace(clinic.ClinicName))
                throw new ArgumentException("Clinic name is required.");

            if (clinic.ClinicName.Length > 150)
                throw new ArgumentException("Clinic name cannot exceed 150 characters.");

            if (!string.IsNullOrEmpty(clinic.Phone) && clinic.Phone.Length > 20)
                throw new ArgumentException("Phone number cannot exceed 20 characters.");

            if (!string.IsNullOrEmpty(clinic.Address) && clinic.Address.Length > 300)
                throw new ArgumentException("Address cannot exceed 300 characters.");

            return await _clinics.CreateAsync(clinic);
        }

        public async Task<bool> UpdateAsync(Clinic clinic)
        {
            // Business validation
            if (string.IsNullOrWhiteSpace(clinic.ClinicName))
                throw new ArgumentException("Clinic name is required.");

            if (clinic.ClinicName.Length > 150)
                throw new ArgumentException("Clinic name cannot exceed 150 characters.");

            if (!string.IsNullOrEmpty(clinic.Phone) && clinic.Phone.Length > 20)
                throw new ArgumentException("Phone number cannot exceed 20 characters.");

            if (!string.IsNullOrEmpty(clinic.Address) && clinic.Address.Length > 300)
                throw new ArgumentException("Address cannot exceed 300 characters.");

            return await _clinics.UpdateAsync(clinic);
        }

        public Task<bool> ToggleActiveAsync(int clinicId, bool active) => _clinics.ToggleActiveAsync(clinicId, active);
        public Task<bool> DeleteAsync(int clinicId) => _clinics.DeleteAsync(clinicId);
    }
}
