using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IPatientRepository
    {
        Task<List<PatientProfile>> GetAllAsync();
        Task<PatientProfile?> GetAsync(int patientId);
        Task<PatientProfile> CreateAsync(PatientProfile profile);
        Task<bool> UpdateAsync(PatientProfile profile);
    }
}
