using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.DAO
{
    public class UserDAO
    {
        private readonly AppointmentBookingDbContext _db;
        public UserDAO(AppointmentBookingDbContext db) => _db = db;
        public Task<List<User>> GetAllAsync() =>
            _db.Users.AsNoTracking().OrderBy(u => u.FullName).ToListAsync();

        public Task<User?> GetByIdAsync(int id) =>
            _db.Users.FirstOrDefaultAsync(u => u.UserId == id);

        public Task<User?> GetByEmailAsync(string email) =>
            _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        public Task<List<DoctorProfile>> ListDoctorsAsync() =>
            _db.DoctorProfiles
               .Include(d => d.User)
               .Include(d => d.Clinic)
               .OrderBy(d => d.User.FullName)
               .ToListAsync();

        public Task<List<User>> ListByRoleAsync(UserRole role, int page = 1, int size = 20) =>
            _db.Users.Where(u => u.Role == role)
                .OrderBy(u => u.FullName)
                .Skip((page - 1) * size).Take(size)
                .ToListAsync();

        public async Task<User> CreateAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UpdateAsync(User user)
        {
            var existingUser = await _db.Users.FindAsync(user.UserId);
            if (existingUser == null)
                return false;

            // Update the tracked entity's properties
            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.Phone = user.Phone;
            existingUser.Role = user.Role;
            existingUser.IsActive = user.IsActive;
            if (!string.IsNullOrEmpty(user.Password))
            {
                existingUser.Password = user.Password;
            }
            existingUser.AvatarUrl = user.AvatarUrl;
            
            await _db.SaveChangesAsync();
            return true;
        }


        // Không xóa nếu còn profile/appointments; do DeleteBehavior.Restrict
        public async Task<bool> DeleteAsync(int userId)
        {
            var hasDoctor = await _db.DoctorProfiles.AnyAsync(x => x.DoctorId == userId);
            var hasPatient = await _db.PatientProfiles.AnyAsync(x => x.PatientId == userId);
            if (hasDoctor || hasPatient) return false;

            var entity = await _db.Users.FindAsync(userId);
            if (entity is null) return false;

            _db.Users.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
