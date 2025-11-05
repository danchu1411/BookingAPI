using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Models
{
    public class DoctorProfile
    {
        // PK = FK -> User
        [Key]
        public int DoctorId { get; set; }
        public User User { get; set; } = null!;

        public int? ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        public int? YearsOfExp { get; set; }

        [MaxLength(600)]
        public string? Bio { get; set; }

        public decimal AvgRating { get; set; } = 0m;   // 0..5
        public int ReviewCount { get; set; } = 0;

        public bool IsAccepting { get; set; } = true;

        public ICollection<DoctorSpecialty> DoctorSpecialties { get; set; } = new List<DoctorSpecialty>();
        public ICollection<DoctorTimeSlot> TimeSlots { get; set; } = new List<DoctorTimeSlot>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
