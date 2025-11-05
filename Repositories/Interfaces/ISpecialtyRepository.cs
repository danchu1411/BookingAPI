using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface ISpecialtyRepository
    {
        Task<List<Specialty>> GetAllAsync();
        Task<Specialty?> GetByIdAsync(int id);
        Task<Specialty> CreateAsync(Specialty specialty);
        Task<bool> UpdateAsync(Specialty specialty);
        Task<bool> DeleteAsync(int id);
    }
}
