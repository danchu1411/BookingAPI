using BusinessObjects.Models;
using DataAccessLayer.DAO;
using Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Impls
{
    public class ClinicRepository : IClinicRepository
    {
        private readonly ClinicDAO _dao;
        public ClinicRepository(ClinicDAO dao) => _dao = dao;

        public Task<List<Clinic>> GetAllAsync(bool onlyActive = true) => _dao.GetAllAsync(onlyActive);
        public Task<Clinic?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);
        public Task<Clinic> CreateAsync(Clinic clinic) => _dao.CreateAsync(clinic);
        public Task<bool> UpdateAsync(Clinic clinic) => _dao.UpdateAsync(clinic);
        public Task<bool> ToggleActiveAsync(int clinicId, bool active) => _dao.ToggleActiveAsync(clinicId, active);
        public Task<bool> DeleteAsync(int clinicId) => _dao.DeleteAsync(clinicId);
    }
}
