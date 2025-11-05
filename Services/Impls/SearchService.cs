using BusinessObjects.Models;
using Repositories.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Impls
{
    public class SearchService : ISearchService
    {
        private readonly IDoctorRepository _doctors;
        private readonly IAppointmentRepository _appointments;
        private readonly IClinicRepository _clinics;

        public SearchService(IDoctorRepository doctors, IAppointmentRepository appointments, IClinicRepository clinics)
        {
            _doctors = doctors;
            _appointments = appointments;
            _clinics = clinics;
        }

        public async Task<List<DoctorProfile>> SearchDoctorsAsync(string? name = null, int? specialtyId = null, int? clinicId = null, decimal? minRating = null)
        {
            var doctors = await _doctors.GetAllAsync();

            var query = doctors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(d => d.User.FullName.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (specialtyId.HasValue)
            {
                query = query.Where(d => d.DoctorSpecialties.Any(ds => ds.SpecialtyId == specialtyId.Value));
            }

            if (clinicId.HasValue)
            {
                query = query.Where(d => d.ClinicId == clinicId.Value);
            }

            if (minRating.HasValue)
            {
                query = query.Where(d => d.AvgRating >= minRating.Value);
            }

            return query.Where(d => d.IsAccepting).ToList();
        }

        public async Task<List<Appointment>> SearchAppointmentsAsync(int? patientId = null, int? doctorId = null, AppointmentStatus? status = null, DateOnly? fromDate = null, DateOnly? toDate = null)
        {
            List<Appointment> appointments;

            if (patientId.HasValue)
            {
                appointments = await _appointments.GetByPatientAsync(patientId.Value);
            }
            else if (doctorId.HasValue)
            {
                appointments = await _appointments.GetByDoctorAsync(doctorId.Value);
            }
            else
            {
                appointments = await _appointments.GetAllAsync();
            }

            var query = appointments.AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(a => a.Slot.SlotDate <= toDate.Value);
            }

            return query.ToList();
        }

        public async Task<List<Clinic>> SearchClinicsAsync(string? name = null, bool? isActive = null)
        {
            var clinics = await _clinics.GetAllAsync(!isActive.HasValue || isActive.Value);

            var query = clinics.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(c => c.ClinicName.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            return query.ToList();
        }
    }
}
