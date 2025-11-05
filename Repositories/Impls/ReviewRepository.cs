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
    public class ReviewRepository : IReviewRepository
    {
        private readonly ReviewDAO _dao;
        public ReviewRepository(ReviewDAO dao) => _dao = dao;

        public Task<List<Review>> ListByDoctorAsync(int doctorId, int page = 1, int size = 20) => _dao.ListByDoctorAsync(doctorId, page, size);
        public Task<Review?> GetByAppointmentAsync(long appointmentId) => _dao.GetByAppointmentAsync(appointmentId);
        public Task<Review> CreateAsync(Review review) => _dao.CreateAsync(review);
    }
}
