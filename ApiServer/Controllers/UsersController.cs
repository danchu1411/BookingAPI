using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly AppointmentBookingDbContext _context;

        public UsersController(IUserService userService, AppointmentBookingDbContext context)
        {
            _userService = userService;
            _context = context;
        }

        /// <summary>
        /// Get all users (OData enabled)
        /// </summary>
        [HttpGet("odata")]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        public IQueryable<User> GetUsersOData()
        {
            return _context.Users
                .Include(u => u.DoctorProfile)
                .Include(u => u.PatientProfile);
        }

        /// <summary>
        /// Get all users
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get user by email
        /// </summary>
        [HttpGet("email/{email}")]
        public async Task<ActionResult<User>> GetUserByEmail(string email)
        {
            try
            {
                var user = await _userService.GetByEmailAsync(email);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Login user with email and password
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<User>> Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = await _userService.GetByEmailAsync(request.Email);
                if (user == null)
                    return Unauthorized(new { message = "Invalid email or password" });

                // Simple password comparison (in production, use proper password hashing)
                if (user.Password != request.Password)
                    return Unauthorized(new { message = "Invalid email or password" });

                if (!user.IsActive)
                    return Unauthorized(new { message = "Account is deactivated" });

                // Return user without password for security
                user.Password = null;
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create new user
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<User>> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                var user = new User
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    Phone = request.Phone,
                    Password = request.PasswordHash,
                    Role = request.Role,
                    IsActive = request.IsActive ?? true
                };

                var createdUser = await _userService.CreateAsync(user);
                return CreatedAtAction(nameof(GetUser), new { id = createdUser.UserId }, createdUser);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Update user
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<User>> UpdateUser(int id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                user.FullName = request.FullName;
                user.Email = request.Email;
                user.Phone = request.Phone;
                // Only update password if provided
                if (request.PasswordHash != null)
                {
                    user.Password = request.PasswordHash;
                }
                user.Role = request.Role;
                user.IsActive = request.IsActive;

                var success = await _userService.UpdateAsync(user);
                if (!success)
                    return BadRequest(new { message = "Failed to update user" });

                return Ok(user);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete user
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            try
            {
                var success = await _userService.DeleteAsync(id);
                if (!success)
                    return NotFound(new { message = "User not found or cannot be deleted" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Upload user avatar
        /// </summary>
        [HttpPost("{id}/avatar")]
        public async Task<ActionResult<AvatarResponse>> UploadAvatar(int id, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "No file uploaded" });

                // Check if user exists
                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                // Generate unique filename
                var fileName = $"avatar_{id}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "avatars");
                
                // Create directory if it doesn't exist
                Directory.CreateDirectory(uploadsPath);
                
                var filePath = Path.Combine(uploadsPath, fileName);
                
                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Update user's avatar URL
                user.AvatarUrl = $"/uploads/avatars/{fileName}";
                await _userService.UpdateAsync(user);

                return Ok(new AvatarResponse { AvatarUrl = user.AvatarUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class CreateUserRequest
    {
        [Required]
        [MaxLength(120)]
        public string FullName { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(500)]
        public string? PasswordHash { get; set; }

        public UserRole Role { get; set; } = UserRole.Patient;

        public bool? IsActive { get; set; }
    }

    public class UpdateUserRequest
    {
        [Required]
        [MaxLength(120)]
        public string FullName { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(500)]
        public string? PasswordHash { get; set; }

        public UserRole Role { get; set; }

        public bool IsActive { get; set; }
    }

    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }

    public class AvatarResponse
    {
        public string AvatarUrl { get; set; } = null!;
    }
}
