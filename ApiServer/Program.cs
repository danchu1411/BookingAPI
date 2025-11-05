
using DataAccessLayer;
using DataAccessLayer.DAO;
using Microsoft.EntityFrameworkCore;
using Repositories.Impls;
using Repositories.Interfaces;
using Services.Impls;
using Services.Interfaces;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using BusinessObjects.Models;

namespace ApiServer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<AppointmentBookingDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("BookingDB")));

            // DAOs
            builder.Services.AddScoped<UserDAO>();
            builder.Services.AddScoped<DoctorProfileDAO>();
            builder.Services.AddScoped<AppointmentDAO>();
            builder.Services.AddScoped<ClinicDAO>();
            builder.Services.AddScoped<PatientProfileDAO>();
            builder.Services.AddScoped<DoctorTimeSlotDAO>();
            builder.Services.AddScoped<ReviewDAO>();
            builder.Services.AddScoped<SpecialtyDAO>();
            builder.Services.AddScoped<DoctorSpecialtyDAO>();

            // Repositories
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddScoped<IClinicRepository, ClinicRepository>();
            builder.Services.AddScoped<IPatientRepository, PatientRepository>();
            builder.Services.AddScoped<ITimeSlotRepository, TimeSlotRepository>();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
            builder.Services.AddScoped<ISpecialtyRepository, SpecialtyRepository>();
            builder.Services.AddScoped<IDoctorSpecialtyRepository, DoctorSpecialtyRepository>();

            // Services
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<ITimeSlotService, TimeSlotService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<ISpecialtyService, SpecialtyService>();
            builder.Services.AddScoped<IDoctorSpecialtyService, DoctorSpecialtyService>();
            builder.Services.AddScoped<ISearchService, SearchService>();
            builder.Services.AddScoped<IReportService, ReportService>();

            builder.Services.AddControllers()
                .AddOData(options => options
                    .Select()
                    .Filter()
                    .OrderBy()
                    .Expand()
                    .Count()
                    .SetMaxTop(100)
                    .AddRouteComponents("odata", GetEdmModel()))
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                    options.JsonSerializerOptions.WriteIndented = true;
                    // Use camelCase naming policy to match Android app
                    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                });
            
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            
            // Add CORS to allow browser/Swagger UI access
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader();
                    });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Enable static file serving for uploaded avatars
            app.UseStaticFiles();
            
            // Use CORS (must be before UseAuthorization)
            app.UseCors("AllowAll");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }

        private static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();
            
            // Configure entity sets for OData
            builder.EntitySet<User>("Users");
            builder.EntitySet<DoctorProfile>("DoctorProfiles");
            builder.EntitySet<PatientProfile>("PatientProfiles");
            builder.EntitySet<Appointment>("Appointments");
            builder.EntitySet<Clinic>("Clinics");
            builder.EntitySet<Specialty>("Specialties");
            // Note: DoctorSpecialty is excluded as it's a junction table with composite key
            builder.EntitySet<DoctorTimeSlot>("DoctorTimeSlots");
            builder.EntitySet<Review>("Reviews");
            
            return builder.GetEdmModel();
        }
    }
}
