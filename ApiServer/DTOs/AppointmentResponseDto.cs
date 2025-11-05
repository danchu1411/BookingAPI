using BusinessObjects.Models;

namespace ApiServer.DTOs
{
    public class AppointmentResponseDto
    {
        public long AppointmentId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public string PatientEmail { get; set; } = null!;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = null!;
        public string DoctorEmail { get; set; } = null!;
        public long SlotId { get; set; }
        public DateOnly SlotDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string? Reason { get; set; }
        public AppointmentStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public decimal? Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DoctorResponseDto
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = null!;
        public string DoctorEmail { get; set; } = null!;
        public int? ClinicId { get; set; }
        public string? ClinicName { get; set; }
        public int? YearsOfExp { get; set; }
        public string? Bio { get; set; }
        public decimal AvgRating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsAccepting { get; set; }
    }

    public class PatientResponseDto
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public string PatientEmail { get; set; } = null!;
        public DateOnly? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? InsuranceNo { get; set; }
        public string? Allergies { get; set; }
    }
}
