using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        /// <summary>
        /// Get reviews by doctor
        /// </summary>
        [HttpGet("doctor/{doctorId}")]
        public async Task<ActionResult<List<Review>>> GetReviewsByDoctor(int doctorId, [FromQuery] int page = 1, [FromQuery] int size = 20)
        {
            try
            {
                if (page < 1) page = 1;
                if (size < 1 || size > 100) size = 20;

                var reviews = await _reviewService.ListByDoctorAsync(doctorId, page, size);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get review by appointment
        /// </summary>
        [HttpGet("appointment/{appointmentId}")]
        public async Task<ActionResult<Review>> GetReviewByAppointment(long appointmentId)
        {
            try
            {
                var review = await _reviewService.GetByAppointmentAsync(appointmentId);
                if (review == null)
                    return NotFound(new { message = "Review not found" });

                return Ok(review);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create new review
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Review>> CreateReview([FromBody] CreateReviewRequest request)
        {
            try
            {
                var review = new Review
                {
                    AppointmentId = request.AppointmentId,
                    DoctorId = request.DoctorId,
                    PatientId = request.PatientId,
                    Rating = request.Rating,
                    Comment = request.Comment
                };

                var createdReview = await _reviewService.CreateAsync(review);
                return CreatedAtAction(nameof(GetReviewByAppointment), new { appointmentId = createdReview.AppointmentId }, createdReview);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class CreateReviewRequest
    {
        [Required]
        public long AppointmentId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        [Range(1, 5)]
        public byte Rating { get; set; }

        [MaxLength(600)]
        public string? Comment { get; set; }
    }
}
