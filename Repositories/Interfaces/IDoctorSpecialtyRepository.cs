using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IDoctorSpecialtyRepository
    {
        Task<List<DoctorSpecialty>> ListByDoctorAsync(int doctorId);
        Task<bool> AddAsync(int doctorId, int specialtyId);
        Task<bool> RemoveAsync(int doctorId, int specialtyId);
    }
}
