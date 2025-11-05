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
    public class SpecialtyRepository : ISpecialtyRepository
    {
        private readonly SpecialtyDAO _dao;
        public SpecialtyRepository(SpecialtyDAO dao) => _dao = dao;

        public Task<List<Specialty>> GetAllAsync() => _dao.GetAllAsync();
        public Task<Specialty?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);
        public Task<Specialty> CreateAsync(Specialty specialty) => _dao.CreateAsync(specialty);
        public Task<bool> UpdateAsync(Specialty specialty) => _dao.UpdateAsync(specialty);
        public Task<bool> DeleteAsync(int id) => _dao.DeleteAsync(id);
    }
}
