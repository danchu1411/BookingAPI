using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Models
{
    public enum UserRole { Admin = 1, Doctor = 2, Patient = 3 }
    public enum Gender { M = 1, F = 2, O = 3 }
    public enum SlotStatus { Open = 1, Closed = 2, Fulled = 3, Blocked = 4 }
    public enum AppointmentStatus { Pending = 1, Confirmed = 2, Completed = 3, Cancelled = 4, NoShow = 5 }
    public enum PaymentStatus { Unpaid = 1, Paid = 2, Refunded = 3 }
}
