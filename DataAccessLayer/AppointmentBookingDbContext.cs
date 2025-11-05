using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    public class AppointmentBookingDbContext : DbContext
    {
        public AppointmentBookingDbContext(DbContextOptions<AppointmentBookingDbContext> opt)
            : base(opt) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Clinic> Clinics => Set<Clinic>();
        public DbSet<Specialty> Specialties => Set<Specialty>();
        public DbSet<DoctorProfile> DoctorProfiles => Set<DoctorProfile>();
        public DbSet<PatientProfile> PatientProfiles => Set<PatientProfile>();
        public DbSet<DoctorSpecialty> DoctorSpecialties => Set<DoctorSpecialty>();
        public DbSet<DoctorTimeSlot> DoctorTimeSlots => Set<DoctorTimeSlot>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // ---------------------- USER ----------------------
            mb.Entity<User>(e =>
            {
                e.Property(x => x.FullName).HasMaxLength(120).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.Role).HasConversion<int>();
            });

            // ---------------------- CLINIC ----------------------
            mb.Entity<Clinic>(e =>
            {
                e.Property(x => x.ClinicName).HasMaxLength(150).IsRequired();
                e.Property(x => x.Address).HasMaxLength(300);
                e.Property(x => x.Phone).HasMaxLength(20);
            });

            // ---------------------- SPECIALTY ----------------------
            mb.Entity<Specialty>(e =>
            {
                e.Property(x => x.SpecialtyName).HasMaxLength(120).IsRequired();
                e.HasIndex(x => x.SpecialtyName).IsUnique();
            });

            // ---------------------- DOCTOR PROFILE ----------------------
            mb.Entity<DoctorProfile>(e =>
            {
                e.HasKey(x => x.DoctorId);
                e.HasOne(x => x.User)
                    .WithOne(u => u.DoctorProfile)
                    .HasForeignKey<DoctorProfile>(x => x.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Clinic)
                    .WithMany(c => c.Doctors)
                    .HasForeignKey(x => x.ClinicId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.Property(x => x.Bio).HasMaxLength(600);
                e.Property(x => x.AvgRating).HasColumnType("decimal(3,2)"); // 0..5
            });

            // ---------------------- PATIENT PROFILE ----------------------
            mb.Entity<PatientProfile>(e =>
            {
                e.HasKey(x => x.PatientId);
                e.HasOne(x => x.User)
                    .WithOne(u => u.PatientProfile)
                    .HasForeignKey<PatientProfile>(x => x.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.Property(x => x.Gender).HasConversion<int>();
                e.Property(x => x.DateOfBirth).HasColumnType("date");
                e.Property(x => x.InsuranceNo).HasMaxLength(50);
                e.Property(x => x.Allergies).HasMaxLength(300);
            });

            // ---------------------- DOCTOR SPECIALTY ----------------------
            mb.Entity<DoctorSpecialty>(e =>
            {
                e.HasKey(x => new { x.DoctorId, x.SpecialtyId });
                e.HasOne(x => x.Doctor)
                    .WithMany(d => d.DoctorSpecialties)
                    .HasForeignKey(x => x.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Specialty)
                    .WithMany(s => s.DoctorSpecialties)
                    .HasForeignKey(x => x.SpecialtyId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------------------- TIME SLOT ----------------------
            mb.Entity<DoctorTimeSlot>(e =>
            {
                e.HasKey(x => x.SlotId);                         // PK rõ ràng
                e.Property(x => x.SlotDate).HasColumnType("date");
                e.Property(x => x.StartTime).HasColumnType("time");
                e.Property(x => x.EndTime).HasColumnType("time");
                e.Property(x => x.Status).HasConversion<int>();
                e.HasIndex(x => new { x.DoctorId, x.SlotDate, x.StartTime, x.EndTime }).IsUnique();
                e.HasOne(x => x.Doctor)
                    .WithMany(d => d.TimeSlots)
                    .HasForeignKey(x => x.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------------------- APPOINTMENT ----------------------
            mb.Entity<Appointment>(e =>
            {
                e.Property(x => x.Status).HasConversion<int>();
                e.HasIndex(x => new { x.PatientId, x.SlotId }).IsUnique();
                e.HasOne(x => x.Patient)
                    .WithMany(p => p.Appointments)
                    .HasForeignKey(x => x.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Doctor)
                    .WithMany(d => d.Appointments)
                    .HasForeignKey(x => x.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Slot)
                    .WithMany(s => s.Appointments)
                    .HasForeignKey(x => x.SlotId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------------------- REVIEW ----------------------
            mb.Entity<Review>(e =>
            {
                e.HasKey(r => r.ReviewId);
                e.Property(r => r.Comment).HasMaxLength(500);
                e.Property(r => r.Rating).IsRequired();
                e.HasIndex(r => r.AppointmentId).IsUnique();     // 1 appointment chỉ 1 review
                e.HasOne(r => r.Doctor)
                    .WithMany(d => d.Reviews)
                    .HasForeignKey(r => r.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(r => r.Patient)
                    .WithMany(p => p.Reviews)
                    .HasForeignKey(r => r.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(r => r.Appointment)
                    .WithOne()                                   // hoặc .WithOne(a => a.Review) nếu có nav
                    .HasForeignKey<Review>(r => r.AppointmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ================================================================
            // ==================== SEED (STATIC VALUES) ======================
            // ================================================================
            var seedNowUtc = new DateTime(2025, 01, 01, 00, 00, 00, DateTimeKind.Utc);
            // Use current date for time slots so they show up today
            var seedToday = DateOnly.FromDateTime(DateTime.Today);
            var seedTomorrow = seedToday.AddDays(1);

            // Clinics
            mb.Entity<Clinic>().HasData(new Clinic
            {
                ClinicId = 1,
                ClinicName = "Phòng khám Đa khoa Trung Tâm",
                Address = "12 Nguyễn Huệ, Q1, TP.HCM",
                Phone = "02812345678",
                IsActive = true
            });

            // Specialties
            mb.Entity<Specialty>().HasData(
                new Specialty { SpecialtyId = 1, SpecialtyName = "Nội tổng quát" },
                new Specialty { SpecialtyId = 2, SpecialtyName = "Tim mạch" },
                new Specialty { SpecialtyId = 3, SpecialtyName = "Nhi khoa" }
            );

            // Users
            mb.Entity<User>().HasData(
                new User { UserId = 1, FullName = "Admin Hệ Thống", Email = "admin@demo.local", Password = "@1", Role = UserRole.Admin, IsActive = true, CreatedAt = seedNowUtc },
                new User { UserId = 2, FullName = "BS. Nguyễn Văn A", Email = "dr.nguyen@demo.local", Password = "@1", Role = UserRole.Doctor, IsActive = true, CreatedAt = seedNowUtc },
                new User { UserId = 3, FullName = "BS. Trần Thị B", Email = "dr.tran@demo.local", Password = "@1", Role = UserRole.Doctor, IsActive = true, CreatedAt = seedNowUtc },
                new User { UserId = 4, FullName = "Bệnh nhân C", Email = "patient.c@demo.local", Password = "@1", Role = UserRole.Patient, IsActive = true, CreatedAt = seedNowUtc },
                new User { UserId = 5, FullName = "Bệnh nhân D", Email = "patient.d@demo.local", Password = "@1", Role = UserRole.Patient, IsActive = true, CreatedAt = seedNowUtc }
            );

            // Doctor/Patient Profiles
            mb.Entity<DoctorProfile>().HasData(
                new DoctorProfile { DoctorId = 2, ClinicId = 1, YearsOfExp = 8, Bio = "BS chuyên Nội tổng quát.", AvgRating = 4.80m, ReviewCount = 100, IsAccepting = true },
                new DoctorProfile { DoctorId = 3, ClinicId = 1, YearsOfExp = 5, Bio = "BS chuyên Tim mạch.", AvgRating = 4.50m, ReviewCount = 50, IsAccepting = true }
            );
            mb.Entity<PatientProfile>().HasData(
                new PatientProfile { PatientId = 4, DateOfBirth = new DateOnly(1998, 6, 15), Gender = Gender.F, InsuranceNo = "BHYT12345", Allergies = "Không" },
                new PatientProfile { PatientId = 5, DateOfBirth = new DateOnly(2000, 1, 10), Gender = Gender.M, InsuranceNo = "BHYT98765", Allergies = "Penicillin" }
            );

            // DoctorSpecialties
            mb.Entity<DoctorSpecialty>().HasData(
                new DoctorSpecialty { DoctorId = 2, SpecialtyId = 1 },
                new DoctorSpecialty { DoctorId = 3, SpecialtyId = 2 }
            );

            // TimeSlots (STATIC dates/times)
            mb.Entity<DoctorTimeSlot>().HasData(
                new DoctorTimeSlot { SlotId = 1, DoctorId = 2, SlotDate = seedToday, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(9, 30), Capacity = 1, Status = SlotStatus.Open, CreatedAt = seedNowUtc },
                new DoctorTimeSlot { SlotId = 2, DoctorId = 2, SlotDate = seedToday, StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(10, 30), Capacity = 1, Status = SlotStatus.Fulled, CreatedAt = seedNowUtc },
                new DoctorTimeSlot { SlotId = 3, DoctorId = 3, SlotDate = seedTomorrow, StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(14, 30), Capacity = 1, Status = SlotStatus.Open, CreatedAt = seedNowUtc }
            );

            // Appointment
            mb.Entity<Appointment>().HasData(
                new Appointment { AppointmentId = 1, PatientId = 4, DoctorId = 2, SlotId = 2, Reason = "Khám định kỳ tổng quát", Status = AppointmentStatus.Confirmed, CreatedAt = seedNowUtc, UpdatedAt = seedNowUtc }
            );
        }
    }
}
