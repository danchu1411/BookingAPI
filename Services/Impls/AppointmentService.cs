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
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appts;
        private readonly IUserRepository _users;
        private readonly ITimeSlotRepository _timeSlots;

        public AppointmentService(IAppointmentRepository appts, IUserRepository users, ITimeSlotRepository timeSlots)
        {
            _appts = appts;
            _users = users;
            _timeSlots = timeSlots;
        }

        public Task<List<Appointment>> GetAllAsync() => _appts.GetAllAsync();
        public Task<Appointment?> GetByIdAsync(long id) => _appts.GetByIdAsync(id);
        public Task<List<Appointment>> GetByDoctorAsync(int doctorId) => _appts.GetByDoctorAsync(doctorId);
        public Task<List<Appointment>> GetByPatientAsync(int patientId) => _appts.GetByPatientAsync(patientId);

        public async Task<Appointment> BookAsync(int patientUserId, int doctorUserId, long slotId, string? reason)
        {
            // Business validation
            var patient = await _users.GetByIdAsync(patientUserId)
                ?? throw new InvalidOperationException("Patient user not found.");
            var doctor = await _users.GetByIdAsync(doctorUserId)
                ?? throw new InvalidOperationException("Doctor user not found.");

            if (patient.Role != UserRole.Patient) 
                throw new InvalidOperationException("User is not a patient.");
            if (doctor.Role != UserRole.Doctor) 
                throw new InvalidOperationException("User is not a doctor.");

            // Validate slot exists and belongs to the doctor
            var slot = await _timeSlots.GetByIdAsync(slotId);
            if (slot == null)
                throw new InvalidOperationException("Time slot not found.");
            if (slot.DoctorId != doctorUserId)
                throw new InvalidOperationException("Time slot does not belong to the specified doctor.");

            // Check if slot is in the future
            if (slot.SlotDate < DateOnly.FromDateTime(DateTime.Today))
                throw new InvalidOperationException("Cannot book appointments for past dates.");

            // Check if slot is today but time has passed
            if (slot.SlotDate == DateOnly.FromDateTime(DateTime.Today) && 
                slot.StartTime < TimeOnly.FromDateTime(DateTime.Now.AddHours(1))) // Allow 1 hour buffer
                throw new InvalidOperationException("Cannot book appointments for time slots that have already started or are too close to start time.");

            // Validate reason length
            if (!string.IsNullOrEmpty(reason) && reason.Length > 500)
                throw new ArgumentException("Reason cannot exceed 500 characters.");

            // DAO handles transaction + duplicate check + capacity management
            return await _appts.BookAsync(patientUserId, doctorUserId, slotId, reason);
        }

        public async Task<bool> UpdateAsync(Appointment appt)
        {
            // Business validation
            if (appt.Price.HasValue && appt.Price < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (!string.IsNullOrEmpty(appt.Reason) && appt.Reason.Length > 500)
                throw new ArgumentException("Reason cannot exceed 500 characters.");

            return await _appts.UpdateAsync(appt);
        }

        public async Task<bool> CancelAppointmentAsync(long appointmentId, int userId, string? reason = null)
        {
            var appointment = await _appts.GetByIdAsync(appointmentId);
            if (appointment == null)
                return false;

            // Check if user has permission to cancel (patient or doctor)
            if (appointment.PatientId != userId && appointment.DoctorId != userId)
                throw new UnauthorizedAccessException("You don't have permission to cancel this appointment.");

            // Check if appointment can be cancelled
            if (appointment.Status == AppointmentStatus.Cancelled)
                throw new InvalidOperationException("Appointment is already cancelled.");

            if (appointment.Status == AppointmentStatus.Completed)
                throw new InvalidOperationException("Cannot cancel completed appointment.");

            // Check if it's too close to appointment time (less than 2 hours)
            var slot = await _timeSlots.GetByIdAsync(appointment.SlotId);
            if (slot != null)
            {
                var appointmentDateTime = slot.SlotDate.ToDateTime(slot.StartTime);
                if (appointmentDateTime <= DateTime.Now.AddHours(2))
                    throw new InvalidOperationException("Cannot cancel appointment less than 2 hours before start time.");
            }

            appointment.Status = AppointmentStatus.Cancelled;
            appointment.UpdatedAt = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(reason))
                appointment.Reason = reason;

            var result = await _appts.UpdateAsync(appointment);
            
            if (result)
            {
                // Mark slot as open if it was fulled
                await _timeSlots.MarkFulledIfNeededAsync(appointment.SlotId);
            }

            return result;
        }

        public async Task<bool> ConfirmAppointmentAsync(long appointmentId, int doctorId)
        {
            var appointment = await _appts.GetByIdAsync(appointmentId);
            if (appointment == null)
                return false;

            if (appointment.DoctorId != doctorId)
                throw new UnauthorizedAccessException("You don't have permission to confirm this appointment.");

            if (appointment.Status != AppointmentStatus.Pending)
                throw new InvalidOperationException("Only pending appointments can be confirmed.");

            appointment.Status = AppointmentStatus.Confirmed;
            appointment.UpdatedAt = DateTime.UtcNow;

            return await _appts.UpdateAsync(appointment);
        }

        public async Task<bool> CompleteAppointmentAsync(long appointmentId, int doctorId)
        {
            var appointment = await _appts.GetByIdAsync(appointmentId);
            if (appointment == null)
                return false;

            if (appointment.DoctorId != doctorId)
                throw new UnauthorizedAccessException("You don't have permission to complete this appointment.");

            if (appointment.Status != AppointmentStatus.Confirmed)
                throw new InvalidOperationException("Only confirmed appointments can be completed.");

            appointment.Status = AppointmentStatus.Completed;
            appointment.UpdatedAt = DateTime.UtcNow;

            return await _appts.UpdateAsync(appointment);
        }

        public Task<bool> DeleteAsync(long id) => _appts.DeleteAsync(id);
    }
}
