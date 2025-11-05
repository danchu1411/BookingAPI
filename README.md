# ?? BookingAPI - Medical Appointment Booking System

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2019+-orange.svg)](https://www.microsoft.com/sql-server)
[![License](https://img.shields.io/badge/license-Educational-green.svg)](LICENSE)

> Backend API cho h? th?ng ??t l?ch kh?m b?c s? tr?c tuy?n - PRN Course Group 3

## ?? T?ng Quan

BookingAPI l? m?t RESTful API ???c x?y d?ng tr?n n?n t?ng .NET 8.0, cung c?p ??y ?? ch?c n?ng cho h? th?ng ??t l?ch kh?m b?nh tr?c tuy?n:

- ?? **Qu?n l? ng??i d?ng** (Admin, B?c s?, B?nh nh?n)
- ?? **Qu?n l? ph?ng kh?m** v? chuy?n khoa
- ?? **??t l?ch h?n** v?i x?c nh?n t? ??ng
- ? **??nh gi? & nh?n x?t** b?c s?
- ?? **T?m ki?m n?ng cao** v?i OData
- ?? **B?o c?o th?ng k?** chi ti?t

## ?? Quick Start

### Y?u C?u H? Th?ng

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server 2019+](https://www.microsoft.com/sql-server) ho?c SQL Server Express
- [Visual Studio 2022+](https://visualstudio.microsoft.com/) (khuy?n ngh?) ho?c VS Code

### C?i ??t

1. **Clone repository**
```bash
git clone https://github.com/gtruynvs/PRN-G3-BookingAppointment-BE.git
cd BookingAPI
git checkout TruyenUpdateVer2
```

2. **C?u h?nh Connection String**

M? file `ApiServer/appsettings.json` v? c?p nh?t connection string:

```json
{
  "ConnectionStrings": {
    "BookingDB": "Server=YOUR_SERVER;Database=AppointmentBooking;Trusted_Connection=True;TrustServerCertificate=true;"
  }
}
```

3. **T?o Database**

```bash
# S? d?ng Package Manager Console trong Visual Studio
Update-Database

# Ho?c s? d?ng .NET CLI
dotnet ef database update --startup-project ApiServer --project DataAccessLayer
```

4. **Ch?y Application**

```bash
cd ApiServer
dotnet run
```

Application s? ch?y t?i: `https://localhost:7xxx`

Swagger UI: `https://localhost:7xxx/swagger`

## ?? T?i Kho?n Demo

D? ?n ?? c? s?n d? li?u m?u (seed data):

| Vai tr? | Email | Password | M? t? |
|---------|-------|----------|-------|
| **Admin** | admin@demo.local | @1 | Qu?n tr? vi?n h? th?ng |
| **Doctor** | dr.nguyen@demo.local | @1 | BS. Nguy?n V?n A (N?i t?ng qu?t) |
| **Doctor** | dr.tran@demo.local | @1 | BS. Tr?n Th? B (Tim m?ch) |
| **Patient** | patient.c@demo.local | @1 | B?nh nh?n C |
| **Patient** | patient.d@demo.local | @1 | B?nh nh?n D |

## ?? T?i Li?u

- **[?? Comprehensive Documentation](DOCUMENTATION.md)** - T?i li?u ??y ?? v? ki?n tr?c, API, database
- **[?? API Guide](API_GUIDE.md)** - H??ng d?n s? d?ng API endpoints
- **[?? OData Implementation Guide](ApiServer/OData_Implementation_Guide.md)** - H??ng d?n s? d?ng OData queries

## ??? Ki?n Tr?c

```
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„          Client Applications             „ 
„      (Web/Mobile/Android App)            „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                  « HTTP/HTTPS
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„       ApiServer (Controllers + DTOs)     „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                  «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„      Services (Business Logic Layer)     „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                  «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„    Repositories (Data Access Abstract)   „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                  «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„   DataAccessLayer (DAOs + DbContext)     „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                  «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„    BusinessObjects (Domain Models)       „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                  «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„         SQL Server Database              „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
```

**Layered Architecture** v?i 5 layers:
- **ApiServer**: Presentation layer (Controllers, DTOs, Swagger)
- **Services**: Business logic layer
- **Repositories**: Data access abstraction
- **DataAccessLayer**: Database operations (DAOs, DbContext)
- **BusinessObjects**: Domain models/entities

## ??? Tech Stack

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 8.0 | Application framework |
| ASP.NET Core Web API | 8.0 | RESTful API |
| Entity Framework Core | 9.0.10 | ORM |
| SQL Server | 2019+ | Database |
| OData | 8.0.11 | Advanced querying |
| Swagger/OpenAPI | 6.6.2 | API documentation |

## ?? Database Schema

**9 b?ng ch?nh:**

- `Users` - Ng??i d?ng (Admin, Doctor, Patient)
- `DoctorProfiles` - H? s? b?c s?
- `PatientProfiles` - H? s? b?nh nh?n
- `Clinics` - Ph?ng kh?m
- `Specialties` - Chuy?n khoa
- `DoctorSpecialties` - B?c s? - Chuy?n khoa (many-to-many)
- `DoctorTimeSlots` - L?ch kh?m c?a b?c s?
- `Appointments` - Cu?c h?n
- `Reviews` - ??nh gi? b?c s?

Xem chi ti?t ERD trong [DOCUMENTATION.md](DOCUMENTATION.md#database-design)

## ?? API Endpoints

### Endpoints Ch?nh

#### User Management
- `POST /api/Users/register` - ??ng k? t?i kho?n
- `POST /api/Users/login` - ??ng nh?p
- `GET /api/Users` - Danh s?ch ng??i d?ng
- `GET /api/Users/{id}` - Chi ti?t ng??i d?ng
- `PUT /api/Users/{id}` - C?p nh?t th?ng tin
- `POST /api/Users/{id}/upload-avatar` - Upload ?nh ??i di?n

#### Doctor Management
- `GET /api/Doctors` - Danh s?ch b?c s?
- `GET /api/Doctors/{id}` - Chi ti?t b?c s?
- `GET /api/Doctors/specialty/{specialtyId}` - B?c s? theo chuy?n khoa
- `POST /api/Doctors` - T?o h? s? b?c s?
- `PUT /api/Doctors/{id}` - C?p nh?t h? s?

#### Appointment Management
- `GET /api/Appointments` - Danh s?ch cu?c h?n
- `POST /api/Appointments/book` - ??t l?ch h?n
- `GET /api/Appointments/doctor/{doctorId}` - L?ch h?n c?a b?c s?
- `GET /api/Appointments/patient/{patientId}` - L?ch h?n c?a b?nh nh?n
- `POST /api/Appointments/{id}/confirm` - X?c nh?n (Doctor)
- `POST /api/Appointments/{id}/cancel` - H?y l?ch h?n
- `POST /api/Appointments/{id}/complete` - Ho?n th?nh (Doctor)

#### Search & Reports
- `GET /api/Search/doctors?name=...&specialtyId=...&minRating=...` - T?m b?c s?
- `GET /api/Search/appointments?status=...&fromDate=...&toDate=...` - T?m l?ch h?n
- `GET /api/Reports/doctors?doctorId=...&fromDate=...&toDate=...` - Th?ng k? b?c s?

### OData Endpoints

H? tr? advanced querying v?i OData protocol:

```
GET /odata/DoctorProfiles?$filter=AvgRating gt 4.5&$expand=User,Clinic&$orderby=AvgRating desc

GET /odata/Appointments?$filter=PatientId eq 4 and Status eq 2&$expand=Doctor,Slot

GET /odata/DoctorTimeSlots?$filter=DoctorId eq 2 and Status eq 1&$expand=Doctor
```

**Capabilities**: `$filter`, `$select`, `$expand`, `$orderby`, `$top`, `$skip`, `$count`

Xem chi ti?t t?i [OData_Implementation_Guide.md](ApiServer/OData_Implementation_Guide.md)

## ?? V? D? S? D?ng

### 1. ??ng nh?p

```bash
POST https://localhost:7xxx/api/Users/login
Content-Type: application/json

{
  "email": "dr.nguyen@demo.local",
  "password": "@1"
}
```

### 2. T?m b?c s? chuy?n khoa Tim m?ch

```bash
GET https://localhost:7xxx/api/Search/doctors?specialtyId=2&minRating=4.0
```

### 3. ??t l?ch h?n

```bash
POST https://localhost:7xxx/api/Appointments/book
Content-Type: application/json

{
  "patientUserId": 4,
  "doctorUserId": 2,
  "slotId": 1,
  "reason": "Kh?m s?c kh?e ??nh k?"
}
```

### 4. ??nh gi? b?c s?

```bash
POST https://localhost:7xxx/api/Reviews
Content-Type: application/json

{
  "appointmentId": 1,
  "doctorId": 2,
  "patientId": 4,
  "rating": 5,
  "comment": "B?c s? t?n t?m, nhi?t t?nh!"
}
```

## ?? L?u ? B?o M?t

**?? QUAN TR?NG**: D? ?n hi?n t?i d?nh cho m?c ??ch h?c t?p v? demo. Tr??c khi tri?n khai production, c?n:

1. ? **M?t kh?u plain text** ¨ ? Hash passwords (BCrypt, Argon2)
2. ? **Kh?ng c? JWT** ¨ ? Implement JWT authentication
3. ? **CORS AllowAll** ¨ ? Configure specific origins
4. ? **Kh?ng c? rate limiting** ¨ ? Add rate limiting
5. ? **Kh?ng c? logging** ¨ ? Add Serilog/NLog

Xem chi ti?t trong [DOCUMENTATION.md - Security Considerations](DOCUMENTATION.md#security-considerations)

## ?? Roadmap

### Phase 1 - Security (?u ti?n cao)
- [ ] JWT Authentication
- [ ] Password hashing (BCrypt)
- [ ] Role-based authorization
- [ ] Secure CORS policy

### Phase 2 - Features
- [ ] Email notifications (SendGrid)
- [ ] SMS notifications (Twilio)
- [ ] Payment integration (VNPay/Momo)
- [ ] File upload (medical records)

### Phase 3 - Performance
- [ ] Redis caching
- [ ] Background jobs (Hangfire)
- [ ] Real-time notifications (SignalR)
- [ ] Database indexing optimization

### Phase 4 - DevOps
- [ ] Docker containerization
- [ ] CI/CD pipeline (GitHub Actions)
- [ ] Azure App Service deployment
- [ ] Application monitoring

## ?? Testing

### Manual Testing v?i Swagger

1. M? `https://localhost:7xxx/swagger`
2. Expand endpoint mu?n test
3. Click "Try it out"
4. Nh?p parameters
5. Click "Execute"

### API Testing v?i Postman

Import collection t? `postman_collection.json` (n?u c?)

### Unit Testing (TODO)

```bash
# Ch?y tests
dotnet test
```

## ?? C?u Tr?c Project

```
BookingAPI/
„¥„Ÿ„Ÿ ApiServer/              # API Layer
„    „¥„Ÿ„Ÿ Controllers/        # API Controllers
„    „¥„Ÿ„Ÿ DTOs/              # Data Transfer Objects
„    „¤„Ÿ„Ÿ wwwroot/           # Static files (avatars)
„¥„Ÿ„Ÿ Services/              # Business Logic Layer
„    „¥„Ÿ„Ÿ Interfaces/        # Service interfaces
„    „¤„Ÿ„Ÿ Impls/            # Service implementations
„¥„Ÿ„Ÿ Repositories/          # Data Access Abstraction
„    „¥„Ÿ„Ÿ Interfaces/        # Repository interfaces
„    „¤„Ÿ„Ÿ Impls/            # Repository implementations
„¥„Ÿ„Ÿ DataAccessLayer/       # Database Layer
„    „¥„Ÿ„Ÿ DAO/              # Data Access Objects
„    „¥„Ÿ„Ÿ Migrations/       # EF Core migrations
„    „¤„Ÿ„Ÿ AppointmentBookingDbContext.cs
„¥„Ÿ„Ÿ BusinessObjects/       # Domain Models
„    „¤„Ÿ„Ÿ Models/           # Entity classes
„¥„Ÿ„Ÿ DOCUMENTATION.md       # Comprehensive documentation
„¥„Ÿ„Ÿ API_GUIDE.md          # API usage guide
„¤„Ÿ„Ÿ README.md             # This file
```

## ?? Contributing

D? ?n n?y d?nh cho m?c ??ch h?c t?p. N?u mu?n ??ng g?p:

1. Fork repository
2. T?o feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. M? Pull Request

## ?? Li?n H?

- **Repository**: https://github.com/gtruynvs/PRN-G3-BookingAppointment-BE
- **Branch**: TruyenUpdateVer2
- **Course**: PRN (Programming with .NET)
- **Team**: Group 3

## ?? License

D? ?n n?y ???c ph?t tri?n cho m?c ??ch gi?o d?c trong kh?a h?c PRN.

---

? **Star** repository n?u b?n th?y d? ?n h?u ?ch!

?? **??c [DOCUMENTATION.md](DOCUMENTATION.md)** ?? hi?u s?u h?n v? ki?n tr?c v? implementation details.
