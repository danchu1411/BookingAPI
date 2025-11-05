using BusinessObjects.Models;
using Repositories.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Services.Impls
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _users;
        public UserService(IUserRepository users) => _users = users;

        public Task<List<User>> GetAllAsync() => _users.GetAllAsync();
        public Task<User?> GetByIdAsync(int id) => _users.GetByIdAsync(id);
        public Task<User?> GetByEmailAsync(string email) => _users.GetByEmailAsync(email);

        public async Task<User> CreateAsync(User user)
        {
            // Business validation
            if (string.IsNullOrWhiteSpace(user.FullName))
                throw new ArgumentException("Full name is required.");

            if (user.FullName.Length > 120)
                throw new ArgumentException("Full name cannot exceed 120 characters.");

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentException("Email is required.");

            if (user.Email.Length > 150)
                throw new ArgumentException("Email cannot exceed 150 characters.");

            if (!IsValidEmail(user.Email))
                throw new ArgumentException("Invalid email format.");

            if (!string.IsNullOrEmpty(user.Phone) && user.Phone.Length > 20)
                throw new ArgumentException("Phone number cannot exceed 20 characters.");

            if (!string.IsNullOrEmpty(user.Password) && user.Password.Length > 100)
                throw new ArgumentException("Password hash cannot exceed 100 characters.");

            // Check for duplicate email
            var existingUser = await _users.GetByEmailAsync(user.Email);
            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists.");

            return await _users.CreateAsync(user);
        }

        public async Task<bool> UpdateAsync(User user)
        {
            // Business validation
            if (string.IsNullOrWhiteSpace(user.FullName))
                throw new ArgumentException("Full name is required.");

            if (user.FullName.Length > 120)
                throw new ArgumentException("Full name cannot exceed 120 characters.");

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentException("Email is required.");

            if (user.Email.Length > 150)
                throw new ArgumentException("Email cannot exceed 150 characters.");

            if (!IsValidEmail(user.Email))
                throw new ArgumentException("Invalid email format.");

            if (!string.IsNullOrEmpty(user.Phone) && user.Phone.Length > 20)
                throw new ArgumentException("Phone number cannot exceed 20 characters.");

            if (!string.IsNullOrEmpty(user.Password) && user.Password.Length > 500)
                throw new ArgumentException("Password hash cannot exceed 500 characters.");

            // Check for duplicate email excluding current user
            var existingUser = await _users.GetByEmailAsync(user.Email);
            if (existingUser != null && existingUser.UserId != user.UserId)
                throw new InvalidOperationException("User with this email already exists.");

            return await _users.UpdateAsync(user);
        }

        public Task<bool> DeleteAsync(int id) => _users.DeleteAsync(id);

        private static bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }
    }
}
