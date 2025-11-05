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
    public class DoctorSpecialtyRepository : IDoctorSpecialtyRepository
    {
        private readonly DoctorSpecialtyDAO _dao;
        public DoctorSpecialtyRepository(DoctorSpecialtyDAO dao) => _dao = dao;

        public Task<List<DoctorSpecialty>> ListByDoctorAsync(int doctorId) => _dao.ListByDoctorAsync(doctorId);
        public Task<bool> AddAsync(int doctorId, int specialtyId) => _dao.AddAsync(doctorId, specialtyId);
        public Task<bool> RemoveAsync(int doctorId, int specialtyId) => _dao.RemoveAsync(doctorId, specialtyId);
    }
}
