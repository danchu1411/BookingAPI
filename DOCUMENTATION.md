# ?? BOOKINGAPI - COMPREHENSIVE DOCUMENTATION
## Medical Appointment Booking System Backend

**Version**: 1.0  
**Last Updated**: January 2025  
**Project**: BookingAPI  
**Repository**: https://github.com/gtruynvs/PRN-G3-BookingAppointment-BE  
**Branch**: TruyenUpdateVer2  
**Framework**: .NET 8.0  
**Team**: PRN Course - Group 3

---

## ?? Table of Contents

1. [Project Overview](#1-project-overview)
2. [System Architecture](#2-system-architecture)
3. [Technology Stack](#3-technology-stack)
4. [Database Design](#4-database-design)
5. [Project Structure](#5-project-structure)
6. [API Endpoints](#6-api-endpoints)
7. [Business Logic](#7-business-logic)
8. [Setup & Installation](#8-setup--installation)
9. [Configuration](#9-configuration)
10. [Security Considerations](#10-security-considerations)
11. [Performance Optimization](#11-performance-optimization)
12. [Deployment](#12-deployment)
13. [Future Enhancements](#13-future-enhancements)
14. [Troubleshooting](#14-troubleshooting)

---

## 1. Project Overview

### 1.1 Project Information

| Property | Value |
|----------|-------|
| **Project Name** | BookingAPI |
| **Type** | Medical Appointment Booking System Backend |
| **Framework** | ASP.NET Core Web API (.NET 8.0) |
| **Database** | SQL Server (Entity Framework Core 9.0.10) |
| **Architecture** | N-Layer (Layered) Architecture |
| **API Style** | RESTful + OData |
| **Documentation** | Swagger/OpenAPI |

### 1.2 Purpose

BookingAPI cung c?p backend cho h? th?ng ??t l?ch kh?m b?c s? tr?c tuy?n, h? tr?:

- **?? Patients**: T?m b?c s?, ??t l?ch h?n, ??nh gi? d?ch v?
- **????? Doctors**: Qu?n l? l?ch kh?m, x?c nh?n/ho?n th?nh cu?c h?n
- **?? Administrators**: Qu?n l? h? th?ng, ph?ng kh?m, chuy?n khoa

### 1.3 Key Features

? **User Management**
- ??ng k?/??ng nh?p v?i 3 vai tr?: Admin, Doctor, Patient
- Upload avatar
- Qu?n l? tr?ng th?i active/inactive

? **Doctor Profile Management**
- CRUD h? s? b?c s?
- G?n nhi?u chuy?n khoa (many-to-many relationship)
- T?nh n?ng ch?p nh?n/t? ch?i l?ch h?n
- T? ??ng t?nh rating trung b?nh

? **Time Slot Scheduling**
- T?o/c?p nh?t/h?y l?ch kh?m
- Qu?n l? tr?ng th?i: Open, Fulled, Cancelled
- Validation ng?n tr?ng l?p

? **Appointment Booking**
- Workflow: Pending ¨ Confirmed ¨ Completed/Cancelled
- Payment status tracking
- Business rules validation

? **Review & Rating System**
- 1 appointment = 1 review
- Rating 1-5 stars
- T? ??ng c?p nh?t AvgRating c?a b?c s?

? **Advanced Search**
- T?m b?c s? theo: t?n, chuy?n khoa, ph?ng kh?m, rating
- T?m cu?c h?n theo: b?nh nh?n, b?c s?, tr?ng th?i, kho?ng th?i gian
- OData support cho query ph?c t?p

? **Reports & Statistics**
- Th?ng k? b?c s?: s? cu?c h?n, doanh thu
- Th?ng k? ph?ng kh?m
- Ph?n b? tr?ng th?i cu?c h?n

---

## 2. System Architecture

### 2.1 Layered Architecture

```
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„                     CLIENT LAYER                         „ 
„           (Web/Mobile/Android Applications)              „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                           « HTTP/HTTPS
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„               PRESENTATION LAYER                         „ 
„                    (ApiServer)                           „ 
„   „¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¦„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¦„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢        „ 
„   „  Controllers  „      DTOs     „    Swagger    „         „ 
„   „¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¨„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¨„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£        „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                           «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„             BUSINESS LOGIC LAYER                         „ 
„                   (Services)                             „ 
„   „¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢  „ 
„   „  IUserService, IDoctorService, etc.              „   „ 
„   „  Validation, Business Rules, Transactions        „   „ 
„   „¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£  „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                           «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„        DATA ACCESS ABSTRACTION LAYER                     „ 
„                  (Repositories)                          „ 
„   „¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢  „ 
„   „  IUserRepository, IDoctorRepository, etc.        „   „ 
„   „  Repository Pattern Implementation              „   „ 
„   „¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£  „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                           «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„              DATA ACCESS LAYER                           „ 
„         (DataAccessLayer - DAOs)                         „ 
„   „¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢  „ 
„   „  UserDAO, DoctorProfileDAO, etc.                 „   „ 
„   „  AppointmentBookingDbContext                     „   „ 
„   „  Entity Framework Core Operations               „   „ 
„   „¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£  „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                           «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„                 DOMAIN LAYER                             „ 
„              (BusinessObjects)                           „ 
„   „¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢  „ 
„   „  User, DoctorProfile, Appointment, etc.          „   „ 
„   „  Domain Models & Entity Definitions              „   „ 
„   „¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£  „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
                           «
„¡„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„¢
„                  DATABASE LAYER                          „ 
„               SQL Server Database                        „ 
„         (AppointmentBooking Database)                    „ 
„¤„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„Ÿ„£
```

### 2.2 Design Patterns

| Pattern | Implementation | Purpose |
|---------|---------------|---------|
| **Repository Pattern** | `IUserRepository`, `UserRepository` | Abstracts data access |
| **Service Layer** | `IUserService`, `UserService` | Encapsulates business logic |
| **Dependency Injection** | ASP.NET Core DI Container | Loose coupling |
| **DTO Pattern** | `AppointmentResponseDto` | Data transfer |
| **Unit of Work** | `DbContext` | Transaction management |

### 2.3 Request Flow

```
Client ¨ Controller ¨ Service ¨ Repository ¨ DAO ¨ DbContext ¨ Database
         «            «          «            «       «          «
      Validate    Business    Abstract    Query   EF Core    SQL
       Input       Logic       Data       Data    Query     Server
```

---

## 3. Technology Stack

### 3.1 Backend Technologies

| Technology | Version | Purpose |
|------------|---------|---------|
| **.NET** | 8.0 | Application framework |
| **ASP.NET Core** | 8.0 | Web API framework |
| **Entity Framework Core** | 9.0.10 | ORM |
| **SQL Server** | 2019+ | Database |
| **C#** | 12.0 | Programming language |

### 3.2 Key NuGet Packages

```xml
<!-- ApiServer -->
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.10" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.10" />
<PackageReference Include="Microsoft.AspNetCore.OData" Version="8.0.11" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />

<!-- DataAccessLayer -->
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.10" />
```

---

## 4. Database Design

### 4.1 Database Schema

**Database Name**: `AppointmentBooking`  
**Total Tables**: 9

| Table | Primary Key | Description |
|-------|-------------|-------------|
| Users | UserId | System users |
| DoctorProfiles | DoctorId (FK to Users) | Doctor info |
| PatientProfiles | PatientId (FK to Users) | Patient info |
| Clinics | ClinicId | Medical clinics |
| Specialties | SpecialtyId | Medical specialties |
| DoctorSpecialties | DoctorId, SpecialtyId | M:N relationship |
| DoctorTimeSlots | SlotId | Doctor schedules |
| Appointments | AppointmentId | Bookings |
| Reviews | ReviewId | Doctor reviews |

### 4.2 Entity Models

#### User
```csharp
public class User
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }          // Unique
    public string? Phone { get; set; }
    public string? Password { get; set; }      // Plain text (demo only)
    public UserRole Role { get; set; }         // 1=Admin, 2=Doctor, 3=Patient
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? AvatarUrl { get; set; }
    
    // Navigation
    public DoctorProfile? DoctorProfile { get; set; }
    public PatientProfile? PatientProfile { get; set; }
}
```

#### DoctorProfile
```csharp
public class DoctorProfile
{
    public int DoctorId { get; set; }          // PK & FK to User
    public int? ClinicId { get; set; }
    public int? YearsOfExp { get; set; }
    public string? Bio { get; set; }
    public decimal AvgRating { get; set; }     // 0.00-5.00
    public int ReviewCount { get; set; }
    public bool IsAccepting { get; set; }
    
    // Navigation
    public User User { get; set; }
    public Clinic? Clinic { get; set; }
    public ICollection<DoctorSpecialty> DoctorSpecialties { get; set; }
    public ICollection<DoctorTimeSlot> TimeSlots { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
    public ICollection<Review> Reviews { get; set; }
}
```

#### Appointment
```csharp
public class Appointment
{
    public long AppointmentId { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public long SlotId { get; set; }
    public string? Reason { get; set; }
    public AppointmentStatus Status { get; set; }      // 1=Pending, 2=Confirmed, 3=Cancelled, 4=Completed
    public PaymentStatus PaymentStatus { get; set; }   // 1=Unpaid, 2=Paid
    public decimal? Price { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation
    public PatientProfile Patient { get; set; }
    public DoctorProfile Doctor { get; set; }
    public DoctorTimeSlot Slot { get; set; }
    public Review? Review { get; set; }
}
```

#### DoctorTimeSlot
```csharp
public class DoctorTimeSlot
{
    public long SlotId { get; set; }
    public int DoctorId { get; set; }
    public DateOnly SlotDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public byte Capacity { get; set; }
    public SlotStatus Status { get; set; }     // 1=Open, 2=Fulled, 3=Cancelled
    public DateTime CreatedAt { get; set; }
    
    // Navigation
    public DoctorProfile Doctor { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
}
```

#### Review
```csharp
public class Review
{
    public long ReviewId { get; set; }
    public long AppointmentId { get; set; }    // Unique
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
    public byte Rating { get; set; }           // 1-5
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation
    public Appointment Appointment { get; set; }
    public DoctorProfile Doctor { get; set; }
    public PatientProfile Patient { get; set; }
}
```

### 4.3 Enumerations

```csharp
// User Roles
public enum UserRole
{
    Admin = 1,
    Doctor = 2,
    Patient = 3
}

// Slot Status
public enum SlotStatus
{
    Open = 1,
    Fulled = 2,
    Cancelled = 3
}

// Appointment Status
public enum AppointmentStatus
{
    Pending = 1,
    Confirmed = 2,
    Cancelled = 3,
    Completed = 4
}

// Payment Status
public enum PaymentStatus
{
    Unpaid = 1,
    Paid = 2
}

// Gender
public enum Gender
{
    M = 1,  // Male
    F = 2   // Female
}
```

### 4.4 Key Constraints

#### Unique Indexes
```sql
-- Users.Email must be unique
CREATE UNIQUE INDEX IX_Users_Email ON Users(Email)

-- Specialties.SpecialtyName must be unique
CREATE UNIQUE INDEX IX_Specialties_SpecialtyName ON Specialties(SpecialtyName)

-- No duplicate slots
CREATE UNIQUE INDEX IX_DoctorTimeSlots_DoctorId_SlotDate_StartTime_EndTime 
  ON DoctorTimeSlots(DoctorId, SlotDate, StartTime, EndTime)

-- Patient cannot book same slot twice
CREATE UNIQUE INDEX IX_Appointments_PatientId_SlotId ON Appointments(PatientId, SlotId)

-- One appointment = one review
CREATE UNIQUE INDEX IX_Reviews_AppointmentId ON Reviews(AppointmentId)
```

#### Foreign Keys
- All FKs use `ON DELETE RESTRICT` to prevent cascading deletes
- Ensures data integrity
- Requires explicit deletion handling

### 4.5 Seed Data

D? ?n c? s?n d? li?u m?u:

```csharp
// Users (Password: @1 for all)
UserId=1: admin@demo.local (Admin)
UserId=2: dr.nguyen@demo.local (Doctor - N?i t?ng qu?t)
UserId=3: dr.tran@demo.local (Doctor - Tim m?ch)
UserId=4: patient.c@demo.local (Patient)
UserId=5: patient.d@demo.local (Patient)

// Clinic
ClinicId=1: Ph?ng kh?m ?a khoa Trung T?m (12 Nguy?n Hu?, Q1, TP.HCM)

// Specialties
SpecialtyId=1: N?i t?ng qu?t
SpecialtyId=2: Tim m?ch
SpecialtyId=3: Nhi khoa

// TimeSlots
SlotId=1: Doctor 2, Today 09:00-09:30 (Open)
SlotId=2: Doctor 2, Today 10:00-10:30 (Fulled)
SlotId=3: Doctor 3, Tomorrow 14:00-14:30 (Open)

// Appointments
AppointmentId=1: Patient 4 ¨ Doctor 2, Slot 2 (Confirmed)
```

---

## 5. Project Structure

```
BookingAPI/
„ 
„¥„Ÿ„Ÿ ApiServer/                          # Presentation Layer
„    „¥„Ÿ„Ÿ Controllers/
„    „    „¥„Ÿ„Ÿ AppointmentsController.cs
„    „    „¥„Ÿ„Ÿ UsersController.cs
„    „    „¥„Ÿ„Ÿ DoctorsController.cs
„    „    „¥„Ÿ„Ÿ PatientsController.cs
„    „    „¥„Ÿ„Ÿ ClinicsController.cs
„    „    „¥„Ÿ„Ÿ SpecialtiesController.cs
„    „    „¥„Ÿ„Ÿ DoctorSpecialtiesController.cs
„    „    „¥„Ÿ„Ÿ TimeSlotsController.cs
„    „    „¥„Ÿ„Ÿ ReviewsController.cs
„    „    „¥„Ÿ„Ÿ SearchController.cs
„    „    „¤„Ÿ„Ÿ ReportsController.cs
„    „¥„Ÿ„Ÿ DTOs/
„    „    „¥„Ÿ„Ÿ AppointmentResponseDto.cs
„    „    „¤„Ÿ„Ÿ ... (other DTOs)
„    „¥„Ÿ„Ÿ wwwroot/                       # Static files
„    „¥„Ÿ„Ÿ Program.cs
„    „¥„Ÿ„Ÿ appsettings.json
„    „¤„Ÿ„Ÿ OData_Implementation_Guide.md
„ 
„¥„Ÿ„Ÿ Services/                          # Business Logic Layer
„    „¥„Ÿ„Ÿ Interfaces/
„    „    „¥„Ÿ„Ÿ IUserService.cs
„    „    „¥„Ÿ„Ÿ IDoctorService.cs
„    „    „¤„Ÿ„Ÿ ... (10+ interfaces)
„    „¤„Ÿ„Ÿ Impls/
„        „¥„Ÿ„Ÿ UserService.cs
„        „¥„Ÿ„Ÿ DoctorService.cs
„        „¤„Ÿ„Ÿ ... (implementations)
„ 
„¥„Ÿ„Ÿ Repositories/                      # Data Access Abstraction
„    „¥„Ÿ„Ÿ Interfaces/
„    „    „¤„Ÿ„Ÿ I*Repository.cs (8 interfaces)
„    „¤„Ÿ„Ÿ Impls/
„        „¤„Ÿ„Ÿ *Repository.cs (implementations)
„ 
„¥„Ÿ„Ÿ DataAccessLayer/                   # Database Layer
„    „¥„Ÿ„Ÿ DAO/
„    „    „¤„Ÿ„Ÿ *DAO.cs (9 DAOs)
„    „¥„Ÿ„Ÿ Migrations/
„    „¤„Ÿ„Ÿ AppointmentBookingDbContext.cs
„ 
„¥„Ÿ„Ÿ BusinessObjects/                   # Domain Models
„    „¤„Ÿ„Ÿ Models/
„        „¤„Ÿ„Ÿ *.cs (9 entity classes)
„ 
„¥„Ÿ„Ÿ README.md
„¥„Ÿ„Ÿ API_GUIDE.md
„¤„Ÿ„Ÿ DOCUMENTATION.md (this file)
```

---

## 6. API Endpoints

Xem chi ti?t ??y ?? trong [API_GUIDE.md](API_GUIDE.md)

### Quick Reference

#### User Management
- `POST /api/Users/register` - ??ng k?
- `POST /api/Users/login` - ??ng nh?p
- `GET /api/Users` - Danh s?ch users
- `GET /api/Users/{id}` - Chi ti?t user
- `PUT /api/Users/{id}` - C?p nh?t
- `POST /api/Users/{id}/upload-avatar` - Upload ?nh

#### Appointment Management
- `GET /api/Appointments` - Danh s?ch
- `POST /api/Appointments/book` - ??t l?ch
- `POST /api/Appointments/{id}/confirm` - X?c nh?n (Doctor)
- `POST /api/Appointments/{id}/cancel` - H?y
- `POST /api/Appointments/{id}/complete` - Ho?n th?nh (Doctor)

#### Search
- `GET /api/Search/doctors?name=...&specialtyId=...&minRating=...`
- `GET /api/Search/appointments?status=...&fromDate=...&toDate=...`

#### OData
- `GET /odata/DoctorProfiles?$filter=AvgRating gt 4.5&$expand=User,Clinic`
- `GET /odata/Appointments?$filter=PatientId eq 4&$expand=Doctor,Slot`

**Swagger UI**: `https://localhost:7xxx/swagger`

---

## 7. Business Logic

### 7.1 Appointment Booking Workflow

```
1. Patient t?m b?c s? (Search API)
2. Xem available slots (GET /api/TimeSlots/doctor/{id}/available)
3. ??t l?ch (POST /api/Appointments/book)
   „¥„Ÿ Validate slot status = Open
   „¥„Ÿ Check patient kh?ng ??t tr?ng
   „¥„Ÿ Check doctor IsAccepting = true
   „¥„Ÿ Create appointment (Status = Pending)
   „¤„Ÿ Update slot to Fulled if at capacity
4. Doctor x?c nh?n (POST /api/Appointments/{id}/confirm)
   „¤„Ÿ Update status to Confirmed
5. Doctor ho?n th?nh (POST /api/Appointments/{id}/complete)
   „¤„Ÿ Update status to Completed
6. Patient ??nh gi? (POST /api/Reviews)
   „¥„Ÿ Create review
   „¥„Ÿ Update doctor's ReviewCount
   „¤„Ÿ Recalculate doctor's AvgRating
```

### 7.2 Review System Logic

```csharp
// After creating review
public async Task<Review> CreateReviewAsync(Review review)
{
    // 1. Validate appointment is completed
    var appointment = await _appointmentRepo.GetByIdAsync(review.AppointmentId);
    if (appointment.Status != AppointmentStatus.Completed)
        throw new InvalidOperationException("Appointment must be completed");
    
    // 2. Check no existing review
    var existingReview = await _reviewRepo.GetByAppointmentAsync(review.AppointmentId);
    if (existingReview != null)
        throw new InvalidOperationException("Review already exists");
    
    // 3. Create review
    var createdReview = await _reviewRepo.CreateAsync(review);
    
    // 4. Update doctor stats
    var doctor = await _doctorRepo.GetByIdAsync(review.DoctorId);
    doctor.ReviewCount++;
    doctor.AvgRating = await CalculateAvgRatingAsync(review.DoctorId);
    await _doctorRepo.UpdateAsync(doctor);
    
    return createdReview;
}

private async Task<decimal> CalculateAvgRatingAsync(int doctorId)
{
    var reviews = await _reviewRepo.GetByDoctorAsync(doctorId);
    return reviews.Any() ? reviews.Average(r => r.Rating) : 0m;
}
```

### 7.3 Authorization Rules

| Action | Allowed Roles | Additional Checks |
|--------|--------------|-------------------|
| Book Appointment | Patient | Must be active |
| Confirm Appointment | Doctor | Must own the appointment |
| Complete Appointment | Doctor | Must own the appointment |
| Cancel Appointment | Patient, Doctor | Cannot cancel completed |
| Create Review | Patient | Must own appointment, appointment must be completed |
| Create Time Slot | Doctor | - |
| Manage Users | Admin | - |

---

## 8. Setup & Installation

### 8.1 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server 2019+](https://www.microsoft.com/sql-server) or SQL Express
- [Visual Studio 2022+](https://visualstudio.microsoft.com/) (recommended)

### 8.2 Installation Steps

#### 1. Clone Repository
```bash
git clone https://github.com/gtruynvs/PRN-G3-BookingAppointment-BE.git
cd BookingAPI
git checkout TruyenUpdateVer2
```

#### 2. Configure Connection String

Edit `ApiServer/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "BookingDB": "Server=YOUR_SERVER;Database=AppointmentBooking;Trusted_Connection=True;TrustServerCertificate=true;"
  }
}
```

**Examples**:

```json
// Windows Authentication
"BookingDB": "Server=localhost;Database=AppointmentBooking;Trusted_Connection=True;TrustServerCertificate=true;"

// SQL Express
"BookingDB": "Server=localhost\\SQLEXPRESS;Database=AppointmentBooking;Trusted_Connection=True;TrustServerCertificate=true;"

// SQL Authentication
"BookingDB": "Server=localhost;Database=AppointmentBooking;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
```

#### 3. Create Database

**Option A: Visual Studio Package Manager Console**
```powershell
# Set Default Project to DataAccessLayer
Update-Database
```

**Option B: .NET CLI**
```bash
cd DataAccessLayer
dotnet ef database update --startup-project ../ApiServer
```

#### 4. Run Application

**Option A: Visual Studio**
- Open `BookingAPI.sln`
- Set `ApiServer` as Startup Project
- Press F5

**Option B: CLI**
```bash
cd ApiServer
dotnet run
```

Application runs at:
- HTTPS: `https://localhost:7xxx`
- HTTP: `http://localhost:5xxx`

#### 5. Verify Installation

Open browser: `https://localhost:7xxx/swagger`

Test API:
```bash
# Get all users
curl https://localhost:7xxx/api/Users

# Login
curl -X POST https://localhost:7xxx/api/Users/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@demo.local","password":"@1"}'
```

---

## 9. Configuration

### 9.1 appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "BookingDB": "Server=...;Database=AppointmentBooking;..."
  }
}
```

### 9.2 CORS Policy

Trong `Program.cs`:

```csharp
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

app.UseCors("AllowAll");
```

?? **Production**: Thay `AllowAnyOrigin()` b?ng specific origins:
```csharp
policy.WithOrigins("https://yourdomain.com")
      .AllowAnyMethod()
      .AllowAnyHeader();
```

### 9.3 JSON Serialization

```csharp
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Prevent circular reference errors
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        
        // Pretty print
        options.JsonSerializerOptions.WriteIndented = true;
        
        // camelCase naming
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });
```

### 9.4 OData Configuration

```csharp
builder.Services.AddControllers()
    .AddOData(options => options
        .Select()          // $select
        .Filter()          // $filter
        .OrderBy()         // $orderby
        .Expand()          // $expand
        .Count()           // $count
        .SetMaxTop(100)    // Max 100 records
        .AddRouteComponents("odata", GetEdmModel()));
```

---

## 10. Security Considerations

### 10.1 Current Security Issues ??

| Issue | Severity | Status |
|-------|----------|--------|
| **Plain Text Passwords** | ?? Critical | MUST FIX |
| **No JWT Authentication** | ?? Critical | TODO |
| **No Authorization** | ?? Critical | TODO |
| **CORS AllowAll** | ?? High | Configure for production |
| **No Rate Limiting** | ?? High | TODO |
| **No Logging** | ?? Medium | TODO |

### 10.2 Recommended Fixes

#### 1. Password Hashing

```csharp
// Install: dotnet add package BCrypt.Net-Next

// Registration
var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
user.Password = hashedPassword;

// Login
bool isValid = BCrypt.Net.BCrypt.Verify(password, user.Password);
```

#### 2. JWT Authentication

```csharp
// Install: dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer

// appsettings.json
{
  "JwtSettings": {
    "Secret": "your-secret-key-at-least-32-characters-long",
    "Issuer": "BookingAPI",
    "Audience": "BookingApp",
    "ExpiryMinutes": 60
  }
}

// Program.cs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Secret"]))
        };
    });

app.UseAuthentication();
app.UseAuthorization();

// Controller
[Authorize(Roles = "Doctor")]
[HttpPost("{id}/confirm")]
public async Task<ActionResult> ConfirmAppointment(...)
```

#### 3. Rate Limiting

```csharp
// .NET 8 built-in
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("api", opt =>
    {
        opt.PermitLimit = 100;
        opt.Window = TimeSpan.FromMinutes(1);
    });
});

app.UseRateLimiter();

// Controller
[EnableRateLimiting("api")]
public class UsersController : ControllerBase
```

#### 4. Logging

```csharp
// Install: Serilog.AspNetCore

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// appsettings.json
{
  "Serilog": {
    "MinimumLevel": "Information",
    "WriteTo": [
      { "Name": "Console" },
      {
        "Name": "File",
        "Args": { "path": "Logs/log-.txt", "rollingInterval": "Day" }
      }
    ]
  }
}
```

---

## 11. Performance Optimization

### 11.1 Database Indexing

```sql
-- Frequently queried columns
CREATE NONCLUSTERED INDEX IX_Appointments_Status ON Appointments(Status);
CREATE NONCLUSTERED INDEX IX_Appointments_DoctorId_Status ON Appointments(DoctorId, Status);
CREATE NONCLUSTERED INDEX IX_DoctorTimeSlots_DoctorId_SlotDate ON DoctorTimeSlots(DoctorId, SlotDate);
CREATE NONCLUSTERED INDEX IX_Reviews_DoctorId_Rating ON Reviews(DoctorId, Rating);
```

### 11.2 Query Optimization

```csharp
// ? Bad: N+1 Query
var appointments = await _context.Appointments.ToListAsync();
foreach (var apt in appointments)
{
    var patient = await _context.Users.FindAsync(apt.PatientId); // N queries!
}

// ? Good: Eager Loading
var appointments = await _context.Appointments
    .Include(a => a.Patient).ThenInclude(p => p.User)
    .Include(a => a.Doctor).ThenInclude(d => d.User)
    .Include(a => a.Slot)
    .ToListAsync();

// ? Better: Projection
var appointmentDtos = await _context.Appointments
    .Select(a => new AppointmentDto
    {
        AppointmentId = a.AppointmentId,
        PatientName = a.Patient.User.FullName,
        DoctorName = a.Doctor.User.FullName
    })
    .ToListAsync();
```

### 11.3 Caching

```csharp
// Memory cache for static data
builder.Services.AddMemoryCache();

public class SpecialtyService
{
    private readonly IMemoryCache _cache;
    
    public async Task<List<Specialty>> GetAllAsync()
    {
        const string cacheKey = "all_specialties";
        
        if (!_cache.TryGetValue(cacheKey, out List<Specialty> specialties))
        {
            specialties = await _context.Specialties.ToListAsync();
            _cache.Set(cacheKey, specialties, TimeSpan.FromHours(24));
        }
        
        return specialties;
    }
}
```

---

## 12. Deployment

### 12.1 IIS Deployment (Windows Server)

```bash
# 1. Publish
dotnet publish -c Release -o ./publish

# 2. Copy to IIS wwwroot
# 3. Create App Pool (.NET CLR: No Managed Code)
# 4. Configure connection string in appsettings.Production.json
```

### 12.2 Azure App Service

```bash
# Login
az login

# Create resources
az group create --name BookingAPI-RG --location southeastasia
az appservice plan create --name BookingAPI-Plan --resource-group BookingAPI-RG --sku B1
az webapp create --name bookingapi --resource-group BookingAPI-RG --plan BookingAPI-Plan --runtime "DOTNET|8.0"

# Deploy
dotnet publish -c Release
cd bin/Release/net8.0/publish
zip -r deploy.zip .
az webapp deployment source config-zip --resource-group BookingAPI-RG --name bookingapi --src deploy.zip
```

### 12.3 Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ApiServer/ApiServer.csproj", "ApiServer/"]
COPY ["Services/Services.csproj", "Services/"]
COPY ["Repositories/Repositories.csproj", "Repositories/"]
COPY ["DataAccessLayer/DataAccessLayer.csproj", "DataAccessLayer/"]
COPY ["BusinessObjects/BusinessObjects.csproj", "BusinessObjects/"]
RUN dotnet restore "ApiServer/ApiServer.csproj"
COPY . .
WORKDIR "/src/ApiServer"
RUN dotnet build "ApiServer.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ApiServer.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ApiServer.dll"]
```

```bash
# Build & Run
docker build -t bookingapi:latest .
docker run -d -p 8080:80 -e ConnectionStrings__BookingDB="..." bookingapi:latest
```

---

## 13. Future Enhancements

### Phase 1: Security (High Priority)
- [ ] Implement JWT authentication
- [ ] Hash passwords (BCrypt)
- [ ] Role-based authorization
- [ ] Secure CORS policy
- [ ] Rate limiting
- [ ] Input validation

### Phase 2: Features
- [ ] Email notifications (SendGrid)
- [ ] SMS notifications (Twilio)
- [ ] Payment integration (VNPay/Momo)
- [ ] File upload (medical records)
- [ ] Forgot password flow

### Phase 3: Performance
- [ ] Redis caching
- [ ] Background jobs (Hangfire)
- [ ] Real-time notifications (SignalR)
- [ ] Database optimization
- [ ] CDN for static files

### Phase 4: DevOps
- [ ] Docker containerization
- [ ] CI/CD pipeline (GitHub Actions)
- [ ] Kubernetes deployment
- [ ] Application monitoring (Application Insights)
- [ ] Health checks

---

## 14. Troubleshooting

### Issue: Connection String Error

**Symptom**: `SqlException: Cannot open database`

**Solution**:
1. Check SQL Server is running
2. Verify connection string in `appsettings.json`
3. Test connection in SSMS
4. Run `dotnet ef database update`

### Issue: Migration Fails

**Symptom**: `Unable to create an object of type 'AppointmentBookingDbContext'`

**Solution**:
```bash
# Ensure startup project is ApiServer
dotnet ef migrations add MigrationName --startup-project ApiServer --project DataAccessLayer
```

### Issue: Circular Reference Error

**Symptom**: `JsonException: A possible object cycle was detected`

**Solution**:
Already fixed in `Program.cs`:
```csharp
options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
```

### Issue: OData Query Fails

**Symptom**: `ODataException: The query specified in the URI is not valid`

**Solution**:
- Check OData syntax
- Property names are case-sensitive
- Max expansion depth is 3
- Use `$filter` not `filter`

---

## Appendix: HTTP Status Codes

| Code | Description | When Used |
|------|-------------|-----------|
| 200 | OK | Successful GET, PUT |
| 201 | Created | Successful POST |
| 204 | No Content | Successful DELETE |
| 400 | Bad Request | Validation error |
| 401 | Unauthorized | Invalid credentials |
| 403 | Forbidden | Insufficient permissions |
| 404 | Not Found | Resource not found |
| 409 | Conflict | Duplicate resource |
| 500 | Internal Server Error | Unhandled exception |

---

**END OF DOCUMENTATION**

For API usage examples, see [API_GUIDE.md](API_GUIDE.md)  
For quick start, see [README.md](README.md)

**Last Updated**: January 2025  
**Version**: 1.0  
**Contact**: PRN Course - Group 3
