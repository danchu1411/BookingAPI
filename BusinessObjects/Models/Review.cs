using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Models
{
    public class Review
    {
        [Key]
        public long ReviewId { get; set; }

        public long AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!;

        public int DoctorId { get; set; }
        public DoctorProfile Doctor { get; set; } = null!;

        public int PatientId { get; set; }
        public PatientProfile Patient { get; set; } = null!;

        [Range(1, 5)]
        public byte Rating { get; set; }

        [MaxLength(600)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
