using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Models
{
    public class DoctorTimeSlot
    {
        [Key]
        public long SlotId { get; set; }

        public int DoctorId { get; set; }
        public DoctorProfile Doctor { get; set; } = null!;

        public DateOnly SlotDate { get; set; }       // map -> date
        public TimeOnly StartTime { get; set; }      // map -> time
        public TimeOnly EndTime { get; set; }        // map -> time

        public byte Capacity { get; set; } = 1;
        public SlotStatus Status { get; set; } = SlotStatus.Open;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
