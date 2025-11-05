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
    public class PatientRepository : IPatientRepository
    {
        private readonly PatientProfileDAO _dao;
        public PatientRepository(PatientProfileDAO dao) => _dao = dao;

        public Task<List<PatientProfile>> GetAllAsync() => _dao.GetAllAsync();
        public Task<PatientProfile?> GetAsync(int patientId) => _dao.GetAsync(patientId);
        public Task<PatientProfile> CreateAsync(PatientProfile profile) => _dao.CreateAsync(profile);
        public Task<bool> UpdateAsync(PatientProfile profile) => _dao.UpdateAsync(profile);
    }
}
