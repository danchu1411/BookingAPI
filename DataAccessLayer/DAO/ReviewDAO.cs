using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.DAO
{
    public class ReviewDAO
    {
        private readonly AppointmentBookingDbContext _db;
        public ReviewDAO(AppointmentBookingDbContext db) => _db = db;

        public Task<List<Review>> ListByDoctorAsync(int doctorId, int page = 1, int size = 20) =>
            _db.Reviews
               .Where(r => r.DoctorId == doctorId)
               .OrderByDescending(r => r.CreatedAt)
               .Skip((page - 1) * size).Take(size)
               .Include(r => r.Patient).ThenInclude(p => p.User)
               .ToListAsync();

        public Task<Review?> GetByAppointmentAsync(long appointmentId) =>
            _db.Reviews.FirstOrDefaultAsync(r => r.AppointmentId == appointmentId);

        public async Task<Review> CreateAsync(Review rv)
        {
            // Một appointment chỉ được review 1 lần (DB đã có unique index); kiểm tra mềm để trả lỗi đẹp
            if (await _db.Reviews.AnyAsync(r => r.AppointmentId == rv.AppointmentId))
                throw new InvalidOperationException("Appointment already reviewed.");

            _db.Reviews.Add(rv);
            await _db.SaveChangesAsync();

            // Tự cập nhật AvgRating/ReviewCount ở Service hoặc dùng trigger SQL như bạn muốn
            // (ở Code-First có thể cập nhật lại DoctorProfile ở Service)
            return rv;
        }
    }
}
