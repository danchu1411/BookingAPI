using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Models
{
    public class Appointment
    {
        [Key]
        public long AppointmentId { get; set; }

        public int PatientId { get; set; }
        public PatientProfile Patient { get; set; } = null!;

        public int DoctorId { get; set; }
        public DoctorProfile Doctor { get; set; } = null!;

        public long SlotId { get; set; }
        public DoctorTimeSlot Slot { get; set; } = null!;

        public string? Reason { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        public decimal? Price { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Review? Review { get; set; }   // 1-1 optional
    }
}
