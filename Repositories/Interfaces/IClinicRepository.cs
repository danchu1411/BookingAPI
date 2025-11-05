using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IClinicRepository
    {
        Task<List<Clinic>> GetAllAsync(bool onlyActive = true);
        Task<Clinic?> GetByIdAsync(int id);
        Task<Clinic> CreateAsync(Clinic clinic);
        Task<bool> UpdateAsync(Clinic clinic);
        Task<bool> ToggleActiveAsync(int clinicId, bool active);
        Task<bool> DeleteAsync(int clinicId);
    }
}
