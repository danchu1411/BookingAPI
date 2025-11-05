using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ISearchService
    {
        Task<List<DoctorProfile>> SearchDoctorsAsync(string? name = null, int? specialtyId = null, int? clinicId = null, decimal? minRating = null);
        Task<List<Appointment>> SearchAppointmentsAsync(int? patientId = null, int? doctorId = null, AppointmentStatus? status = null, DateOnly? fromDate = null, DateOnly? toDate = null);
        Task<List<Clinic>> SearchClinicsAsync(string? name = null, bool? isActive = null);
    }
}
