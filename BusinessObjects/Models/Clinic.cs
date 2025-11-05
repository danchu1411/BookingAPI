using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Models
{
    public class Clinic
    {
        [Key]
        public int ClinicId { get; set; }

        [Required, MaxLength(150)]
        public string ClinicName { get; set; } = null!;

        [MaxLength(300)]
        public string? Address { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<DoctorProfile> Doctors { get; set; } = new List<DoctorProfile>();
    }
}
