using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IReviewRepository
    {
        Task<List<Review>> ListByDoctorAsync(int doctorId, int page = 1, int size = 20);
        Task<Review?> GetByAppointmentAsync(long appointmentId);
        Task<Review> CreateAsync(Review review);
    }
}
