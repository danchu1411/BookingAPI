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
    public class UserRepository : IUserRepository
    {
        private readonly UserDAO _dao;
        public UserRepository(UserDAO dao) => _dao = dao;

        public Task<List<User>> GetAllAsync() => _dao.GetAllAsync();
        public Task<User?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);
        public Task<User?> GetByEmailAsync(string email) => _dao.GetByEmailAsync(email);
        public Task<User> CreateAsync(User user) => _dao.CreateAsync(user);
        public Task<bool> UpdateAsync(User user) => _dao.UpdateAsync(user);
        public Task<bool> DeleteAsync(int id) => _dao.DeleteAsync(id);
    }
}
