using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        Task<List<DoctorProfile>> GetAllAsync();
        Task<DoctorProfile?> GetByIdAsync(int doctorId);
        Task<List<DoctorProfile>> GetByClinicAsync(int clinicId);
        Task<List<DoctorProfile>> GetBySpecialtyAsync(int specialtyId);
        Task<DoctorProfile> CreateAsync(DoctorProfile doctor);
        Task<bool> UpdateAsync(DoctorProfile doctor);
        Task<bool> DeleteAsync(int doctorId);
    }
}
