using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Models
{
    public class Specialty
    {
        [Key]
        public int SpecialtyId { get; set; }

        [Required, MaxLength(120)]
        public string SpecialtyName { get; set; } = null!;

        public ICollection<DoctorSpecialty> DoctorSpecialties { get; set; } = new List<DoctorSpecialty>();
    }
}
