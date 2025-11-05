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
    public class DoctorRepository : IDoctorRepository
    {
        private readonly DoctorProfileDAO _dao;
        public DoctorRepository(DoctorProfileDAO dao) => _dao = dao;

        public Task<List<DoctorProfile>> GetAllAsync() => _dao.GetAllAsync();
        public Task<DoctorProfile?> GetByIdAsync(int doctorId) => _dao.GetByIdAsync(doctorId);
        public Task<List<DoctorProfile>> GetByClinicAsync(int clinicId) => _dao.GetByClinicAsync(clinicId);
        public Task<List<DoctorProfile>> GetBySpecialtyAsync(int specialtyId) => _dao.GetBySpecialtyAsync(specialtyId);
        public Task<DoctorProfile> CreateAsync(DoctorProfile doctor) => _dao.CreateAsync(doctor);
        public Task<bool> UpdateAsync(DoctorProfile doctor) => _dao.UpdateAsync(doctor);
        public Task<bool> DeleteAsync(int doctorId) => _dao.DeleteAsync(doctorId);
    }
}
