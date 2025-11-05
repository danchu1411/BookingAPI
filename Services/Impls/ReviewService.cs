using BusinessObjects.Models;
using Repositories.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Impls
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviews;
        private readonly IAppointmentRepository _appointments;
        private readonly IDoctorRepository _doctors;

        public ReviewService(IReviewRepository reviews, IAppointmentRepository appointments, IDoctorRepository doctors)
        {
            _reviews = reviews;
            _appointments = appointments;
            _doctors = doctors;
        }

        public Task<List<Review>> ListByDoctorAsync(int doctorId, int page = 1, int size = 20) => 
            _reviews.ListByDoctorAsync(doctorId, page, size);

        public Task<Review?> GetByAppointmentAsync(long appointmentId) => 
            _reviews.GetByAppointmentAsync(appointmentId);

        public async Task<Review> CreateAsync(Review review)
        {
            // Business validation
            if (review.Rating < 1 || review.Rating > 5)
                throw new ArgumentException("Rating must be between 1 and 5.");

            if (!string.IsNullOrEmpty(review.Comment) && review.Comment.Length > 600)
                throw new ArgumentException("Comment cannot exceed 600 characters.");

            // Verify appointment exists and is completed
            var appointment = await _appointments.GetByIdAsync(review.AppointmentId);
            if (appointment == null)
                throw new InvalidOperationException("Appointment not found.");

            if (appointment.Status != AppointmentStatus.Completed)
                throw new InvalidOperationException("Can only review completed appointments.");

            // Verify doctor exists
            var doctor = await _doctors.GetByIdAsync(review.DoctorId);
            if (doctor == null)
                throw new InvalidOperationException("Doctor not found.");

            // Verify patient exists and matches appointment
            if (review.PatientId != appointment.PatientId)
                throw new InvalidOperationException("Patient ID does not match appointment.");

            if (review.DoctorId != appointment.DoctorId)
                throw new InvalidOperationException("Doctor ID does not match appointment.");

            var createdReview = await _reviews.CreateAsync(review);

            // Update doctor's average rating and review count
            await UpdateDoctorRatingAsync(review.DoctorId);

            return createdReview;
        }

        private async Task UpdateDoctorRatingAsync(int doctorId)
        {
            var reviews = await _reviews.ListByDoctorAsync(doctorId, 1, int.MaxValue);
            var doctor = await _doctors.GetByIdAsync(doctorId);
            
            if (doctor != null && reviews.Any())
            {
                doctor.AvgRating = (decimal)reviews.Average(r => r.Rating);
                doctor.ReviewCount = reviews.Count;
                await _doctors.UpdateAsync(doctor);
            }
        }
    }
}
