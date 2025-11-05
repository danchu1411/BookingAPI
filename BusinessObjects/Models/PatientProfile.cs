using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Models
{
    public class PatientProfile
    {
        // PK = FK -> User
        [Key]
        public int PatientId { get; set; }
        public User User { get; set; } = null!;

        public DateOnly? DateOfBirth { get; set; }   // EF Core 8 map -> date
        public Gender? Gender { get; set; }

        [MaxLength(50)]
        public string? InsuranceNo { get; set; }

        [MaxLength(300)]
        public string? Allergies { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
