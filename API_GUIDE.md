# ?? API Usage Guide

H??ng d?n chi ti?t c?ch s? d?ng BookingAPI endpoints.

## ?? Table of Contents

1. [Base URL & Authentication](#base-url--authentication)
2. [User Management](#user-management)
3. [Doctor Management](#doctor-management)
4. [Patient Management](#patient-management)
5. [Appointment Management](#appointment-management)
6. [Time Slot Management](#time-slot-management)
7. [Review System](#review-system)
8. [Search & Filter](#search--filter)
9. [Reports & Statistics](#reports--statistics)
10. [OData Queries](#odata-queries)
11. [Error Handling](#error-handling)

---

## Base URL & Authentication

### Base URL

```
Development: https://localhost:7xxx
Production: https://api.yourdomain.com
```

### Authentication

?? **Hi?n t?i**: Kh?ng c? authentication (demo mode)

?? **Production**: C?n implement JWT authentication

```http
# Future: Authorization header
GET /api/Appointments
Authorization: Bearer {jwt_token}
```

---

## User Management

### 1. ??ng k? t?i kho?n

**Endpoint**: `POST /api/Users/register`

**Request Body**:
```json
{
  "fullName": "Nguy?n V?n Test",
  "email": "test@example.com",
  "password": "@1",
  "phone": "0912345678",
  "role": 3
}
```

**Role Values**:
- `1` = Admin
- `2` = Doctor
- `3` = Patient

**Response** (201 Created):
```json
{
  "userId": 6,
  "fullName": "Nguy?n V?n Test",
  "email": "test@example.com",
  "role": 3,
  "isActive": true,
  "createdAt": "2025-01-02T10:30:00Z"
}
```

### 2. ??ng nh?p

**Endpoint**: `POST /api/Users/login`

**Request Body**:
```json
{
  "email": "dr.nguyen@demo.local",
  "password": "@1"
}
```

**Response** (200 OK):
```json
{
  "userId": 2,
  "fullName": "BS. Nguy?n V?n A",
  "email": "dr.nguyen@demo.local",
  "phone": null,
  "role": 2,
  "isActive": true,
  "createdAt": "2025-01-01T00:00:00Z",
  "avatarUrl": null,
  "doctorProfile": {
    "doctorId": 2,
    "clinicId": 1,
    "yearsOfExp": 8,
    "bio": "BS chuy?n N?i t?ng qu?t.",
    "avgRating": 4.80,
    "reviewCount": 100,
    "isAccepting": true
  }
}
```

### 3. L?y danh s?ch ng??i d?ng

**Endpoint**: `GET /api/Users`

**Response** (200 OK):
```json
[
  {
    "userId": 1,
    "fullName": "Admin H? Th?ng",
    "email": "admin@demo.local",
    "role": 1,
    "isActive": true
  },
  {
    "userId": 2,
    "fullName": "BS. Nguy?n V?n A",
    "email": "dr.nguyen@demo.local",
    "role": 2,
    "isActive": true
  }
]
```

### 4. L?y th?ng tin ng??i d?ng

**Endpoint**: `GET /api/Users/{id}`

**Example**: `GET /api/Users/2`

**Response** (200 OK):
```json
{
  "userId": 2,
  "fullName": "BS. Nguy?n V?n A",
  "email": "dr.nguyen@demo.local",
  "role": 2,
  "isActive": true,
  "doctorProfile": {
    "doctorId": 2,
    "clinicId": 1,
    "yearsOfExp": 8,
    "avgRating": 4.80
  }
}
```

### 5. T?m ng??i d?ng theo email

**Endpoint**: `GET /api/Users/email/{email}`

**Example**: `GET /api/Users/email/dr.nguyen@demo.local`

### 6. C?p nh?t th?ng tin

**Endpoint**: `PUT /api/Users/{id}`

**Request Body**:
```json
{
  "fullName": "BS. Nguy?n V?n A Updated",
  "phone": "0987654321",
  "isActive": true
}
```

**Response** (200 OK):
```json
{
  "userId": 2,
  "fullName": "BS. Nguy?n V?n A Updated",
  "email": "dr.nguyen@demo.local",
  "phone": "0987654321",
  "role": 2,
  "isActive": true
}
```

### 7. Upload avatar

**Endpoint**: `POST /api/Users/{id}/upload-avatar`

**Content-Type**: `multipart/form-data`

**Form Data**:
- `file`: Image file (JPG, PNG)

**Response** (200 OK):
```json
{
  "message": "Avatar uploaded successfully",
  "avatarUrl": "/uploads/avatars/user_2_20250102103045.jpg"
}
```

---

## Doctor Management

### 1. L?y danh s?ch b?c s?

**Endpoint**: `GET /api/Doctors`

**Response** (200 OK):
```json
[
  {
    "doctorId": 2,
    "user": {
      "userId": 2,
      "fullName": "BS. Nguy?n V?n A",
      "email": "dr.nguyen@demo.local"
    },
    "clinic": {
      "clinicId": 1,
      "clinicName": "Ph?ng kh?m ?a khoa Trung T?m"
    },
    "yearsOfExp": 8,
    "bio": "BS chuy?n N?i t?ng qu?t.",
    "avgRating": 4.80,
    "reviewCount": 100,
    "isAccepting": true
  }
]
```

### 2. L?y chi ti?t b?c s?

**Endpoint**: `GET /api/Doctors/{id}`

**Example**: `GET /api/Doctors/2`

### 3. L?y b?c s? theo ph?ng kh?m

**Endpoint**: `GET /api/Doctors/clinic/{clinicId}`

**Example**: `GET /api/Doctors/clinic/1`

### 4. L?y b?c s? theo chuy?n khoa

**Endpoint**: `GET /api/Doctors/specialty/{specialtyId}`

**Example**: `GET /api/Doctors/specialty/1`

### 5. T?o h? s? b?c s?

**Endpoint**: `POST /api/Doctors`

**Request Body**:
```json
{
  "userId": 6,
  "clinicId": 1,
  "yearsOfExp": 5,
  "bio": "B?c s? chuy?n khoa N?i",
  "isAccepting": true
}
```

**Response** (201 Created):
```json
{
  "doctorId": 6,
  "userId": 6,
  "clinicId": 1,
  "yearsOfExp": 5,
  "bio": "B?c s? chuy?n khoa N?i",
  "avgRating": 0.0,
  "reviewCount": 0,
  "isAccepting": true
}
```

### 6. C?p nh?t h? s? b?c s?

**Endpoint**: `PUT /api/Doctors/{id}`

**Request Body**:
```json
{
  "clinicId": 1,
  "yearsOfExp": 10,
  "bio": "B?c s? chuy?n khoa N?i v?i 10 n?m kinh nghi?m",
  "isAccepting": false
}
```

---

## Patient Management

### 1. L?y danh s?ch b?nh nh?n

**Endpoint**: `GET /api/Patients`

### 2. L?y chi ti?t b?nh nh?n

**Endpoint**: `GET /api/Patients/{id}`

**Example**: `GET /api/Patients/4`

**Response** (200 OK):
```json
{
  "patientId": 4,
  "user": {
    "userId": 4,
    "fullName": "B?nh nh?n C",
    "email": "patient.c@demo.local"
  },
  "dateOfBirth": "1998-06-15",
  "gender": 2,
  "insuranceNo": "BHYT12345",
  "allergies": "Kh?ng"
}
```

### 3. T?o h? s? b?nh nh?n

**Endpoint**: `POST /api/Patients`

**Request Body**:
```json
{
  "userId": 6,
  "dateOfBirth": "1995-03-20",
  "gender": 1,
  "insuranceNo": "BHYT99999",
  "allergies": "Penicillin"
}
```

**Gender Values**:
- `1` = Male (M)
- `2` = Female (F)

---

## Appointment Management

### 1. L?y danh s?ch cu?c h?n

**Endpoint**: `GET /api/Appointments`

**Response** (200 OK):
```json
[
  {
    "appointmentId": 1,
    "patientId": 4,
    "patientName": "B?nh nh?n C",
    "patientEmail": "patient.c@demo.local",
    "doctorId": 2,
    "doctorName": "BS. Nguy?n V?n A",
    "doctorEmail": "dr.nguyen@demo.local",
    "slotId": 2,
    "slotDate": "2025-01-02",
    "startTime": "10:00:00",
    "endTime": "10:30:00",
    "reason": "Kh?m ??nh k? t?ng qu?t",
    "status": 2,
    "paymentStatus": 1,
    "price": null,
    "createdAt": "2025-01-01T00:00:00Z",
    "updatedAt": "2025-01-01T00:00:00Z"
  }
]
```

**Status Values**:
- `1` = Pending (Ch? x?c nh?n)
- `2` = Confirmed (?? x?c nh?n)
- `3` = Cancelled (?? h?y)
- `4` = Completed (Ho?n th?nh)

**Payment Status Values**:
- `1` = Unpaid (Ch?a thanh to?n)
- `2` = Paid (?? thanh to?n)

### 2. ??t l?ch h?n

**Endpoint**: `POST /api/Appointments/book`

**Request Body**:
```json
{
  "patientUserId": 4,
  "doctorUserId": 2,
  "slotId": 1,
  "reason": "Kh?m s?c kh?e ??nh k?"
}
```

**Response** (201 Created):
```json
{
  "appointmentId": 2,
  "patientId": 4,
  "patientName": "B?nh nh?n C",
  "doctorId": 2,
  "doctorName": "BS. Nguy?n V?n A",
  "slotId": 1,
  "slotDate": "2025-01-02",
  "startTime": "09:00:00",
  "endTime": "09:30:00",
  "reason": "Kh?m s?c kh?e ??nh k?",
  "status": 1,
  "paymentStatus": 1,
  "createdAt": "2025-01-02T10:30:00Z"
}
```

**Business Rules**:
- Slot ph?i ? tr?ng th?i Open (Status = 1)
- Patient v? Doctor ph?i t?n t?i v? active
- Patient kh?ng th? ??t c?ng 1 slot 2 l?n
- Doctor ph?i ?ang ch?p nh?n l?ch h?n (IsAccepting = true)

### 3. L?y l?ch h?n c?a b?c s?

**Endpoint**: `GET /api/Appointments/doctor/{doctorId}`

**Example**: `GET /api/Appointments/doctor/2`

### 4. L?y l?ch h?n c?a b?nh nh?n

**Endpoint**: `GET /api/Appointments/patient/{patientId}`

**Example**: `GET /api/Appointments/patient/4`

### 5. X?c nh?n l?ch h?n (Doctor only)

**Endpoint**: `POST /api/Appointments/{id}/confirm`

**Request Body**:
```json
{
  "doctorId": 2
}
```

**Response** (200 OK):
```json
{
  "message": "Appointment confirmed successfully"
}
```

**Authorization**: Ch? b?c s? s? h?u cu?c h?n m?i c? th? x?c nh?n

### 6. H?y l?ch h?n

**Endpoint**: `POST /api/Appointments/{id}/cancel`

**Request Body**:
```json
{
  "userId": 4,
  "reason": "B?n vi?c ??t xu?t"
}
```

**Authorization**: Patient ho?c Doctor c? th? h?y

**Constraint**: Kh?ng th? h?y cu?c h?n ?? ho?n th?nh

### 7. Ho?n th?nh l?ch h?n (Doctor only)

**Endpoint**: `POST /api/Appointments/{id}/complete`

**Request Body**:
```json
{
  "doctorId": 2
}
```

**Response** (200 OK):
```json
{
  "message": "Appointment completed successfully"
}
```

### 8. C?p nh?t l?ch h?n

**Endpoint**: `PUT /api/Appointments/{id}`

**Request Body**:
```json
{
  "reason": "Kh?m s?c kh?e t?ng qu?t - Updated",
  "price": 500000
}
```

### 9. X?a l?ch h?n

**Endpoint**: `DELETE /api/Appointments/{id}`

**Response** (204 No Content)

---

## Time Slot Management

### 1. L?y danh s?ch time slots

**Endpoint**: `GET /api/TimeSlots`

### 2. L?y time slots c?a b?c s?

**Endpoint**: `GET /api/TimeSlots/doctor/{doctorId}`

**Example**: `GET /api/TimeSlots/doctor/2`

**Response** (200 OK):
```json
[
  {
    "slotId": 1,
    "doctorId": 2,
    "slotDate": "2025-01-02",
    "startTime": "09:00:00",
    "endTime": "09:30:00",
    "capacity": 1,
    "status": 1,
    "createdAt": "2025-01-01T00:00:00Z"
  }
]
```

**Status Values**:
- `1` = Open (C?n tr?ng)
- `2` = Fulled (?? ??y)
- `3` = Cancelled (?? h?y)

### 3. L?y slots c?n tr?ng c?a b?c s?

**Endpoint**: `GET /api/TimeSlots/doctor/{doctorId}/available`

**Example**: `GET /api/TimeSlots/doctor/2/available`

Tr? v? ch? nh?ng slot c? `Status = 1` (Open)

### 4. T?o time slot

**Endpoint**: `POST /api/TimeSlots`

**Request Body**:
```json
{
  "doctorId": 2,
  "slotDate": "2025-01-15",
  "startTime": "14:00:00",
  "endTime": "14:30:00",
  "capacity": 1
}
```

**Response** (201 Created):
```json
{
  "slotId": 4,
  "doctorId": 2,
  "slotDate": "2025-01-15",
  "startTime": "14:00:00",
  "endTime": "14:30:00",
  "capacity": 1,
  "status": 1,
  "createdAt": "2025-01-02T10:30:00Z"
}
```

**Business Rules**:
- SlotDate ph?i l? h?m nay ho?c t??ng lai
- StartTime < EndTime
- Kh?ng ???c tr?ng slot (DoctorId + SlotDate + StartTime + EndTime = unique)

### 5. C?p nh?t time slot

**Endpoint**: `PUT /api/TimeSlots/{id}`

**Request Body**:
```json
{
  "slotDate": "2025-01-15",
  "startTime": "15:00:00",
  "endTime": "15:30:00",
  "capacity": 2
}
```

### 6. H?y time slot

**Endpoint**: `POST /api/TimeSlots/{id}/cancel`

**Response** (200 OK):
```json
{
  "message": "Time slot cancelled successfully"
}
```

Thay ??i status th?nh `3` (Cancelled)

### 7. X?a time slot

**Endpoint**: `DELETE /api/TimeSlots/{id}`

**Constraint**: Kh?ng th? x?a slot ?? c? appointment

---

## Review System

### 1. L?y ??nh gi? c?a b?c s?

**Endpoint**: `GET /api/Reviews/doctor/{doctorId}?page=1&size=10`

**Query Parameters**:
- `page`: Trang hi?n t?i (default: 1)
- `size`: S? l??ng/trang (default: 20, max: 100)

**Response** (200 OK):
```json
[
  {
    "reviewId": 1,
    "appointmentId": 1,
    "doctorId": 2,
    "doctor": {
      "doctorId": 2,
      "user": {
        "fullName": "BS. Nguy?n V?n A"
      }
    },
    "patientId": 4,
    "patient": {
      "patientId": 4,
      "user": {
        "fullName": "B?nh nh?n C"
      }
    },
    "rating": 5,
    "comment": "B?c s? t?n t?m, nhi?t t?nh!",
    "createdAt": "2025-01-02T10:30:00Z"
  }
]
```

### 2. L?y ??nh gi? theo appointment

**Endpoint**: `GET /api/Reviews/appointment/{appointmentId}`

**Example**: `GET /api/Reviews/appointment/1`

### 3. T?o ??nh gi?

**Endpoint**: `POST /api/Reviews`

**Request Body**:
```json
{
  "appointmentId": 1,
  "doctorId": 2,
  "patientId": 4,
  "rating": 5,
  "comment": "B?c s? r?t t?t, kh?m b?nh k? l??ng!"
}
```

**Response** (201 Created):
```json
{
  "reviewId": 2,
  "appointmentId": 1,
  "doctorId": 2,
  "patientId": 4,
  "rating": 5,
  "comment": "B?c s? r?t t?t, kh?m b?nh k? l??ng!",
  "createdAt": "2025-01-02T10:30:00Z"
}
```

**Business Rules**:
- Appointment ph?i ? tr?ng th?i Completed (Status = 4)
- M?i appointment ch? c? 1 review (unique constraint)
- Rating ph?i t? 1-5
- Patient ph?i l? ch? s? h?u appointment
- Sau khi t?o review:
  - ReviewCount c?a doctor t?ng l?n
  - AvgRating ???c t?nh l?i

**Rating Values**: 1, 2, 3, 4, 5 (stars)

### 4. C?p nh?t ??nh gi?

**Endpoint**: `PUT /api/Reviews/{id}`

**Request Body**:
```json
{
  "rating": 4,
  "comment": "Updated review comment"
}
```

### 5. X?a ??nh gi?

**Endpoint**: `DELETE /api/Reviews/{id}`

**Response** (204 No Content)

**Effect**: ReviewCount gi?m, AvgRating ???c t?nh l?i

---

## Search & Filter

### 1. T?m ki?m b?c s?

**Endpoint**: `GET /api/Search/doctors`

**Query Parameters**:
- `name`: T?n b?c s? (partial match, case-insensitive)
- `specialtyId`: ID chuy?n khoa
- `clinicId`: ID ph?ng kh?m
- `minRating`: Rating t?i thi?u

**Examples**:

```
# T?m b?c s? c? t?n ch?a "Nguy?n"
GET /api/Search/doctors?name=Nguy?n

# T?m b?c s? chuy?n khoa Tim m?ch
GET /api/Search/doctors?specialtyId=2

# T?m b?c s? rating >= 4.5
GET /api/Search/doctors?minRating=4.5

# K?t h?p nhi?u filters
GET /api/Search/doctors?specialtyId=1&minRating=4.0&clinicId=1
```

**Response** (200 OK):
```json
[
  {
    "doctorId": 2,
    "user": {
      "fullName": "BS. Nguy?n V?n A",
      "email": "dr.nguyen@demo.local"
    },
    "clinic": {
      "clinicName": "Ph?ng kh?m ?a khoa Trung T?m"
    },
    "specialties": [
      {
        "specialtyId": 1,
        "specialtyName": "N?i t?ng qu?t"
      }
    ],
    "avgRating": 4.80,
    "reviewCount": 100,
    "isAccepting": true
  }
]
```

### 2. T?m ki?m cu?c h?n

**Endpoint**: `GET /api/Search/appointments`

**Query Parameters**:
- `patientId`: ID b?nh nh?n
- `doctorId`: ID b?c s?
- `status`: Tr?ng th?i (1=Pending, 2=Confirmed, 3=Cancelled, 4=Completed)
- `fromDate`: Ng?y b?t ??u (YYYY-MM-DD)
- `toDate`: Ng?y k?t th?c (YYYY-MM-DD)

**Examples**:

```
# T?m t?t c? cu?c h?n c?a b?nh nh?n 4
GET /api/Search/appointments?patientId=4

# T?m cu?c h?n ?? x?c nh?n
GET /api/Search/appointments?status=2

# T?m cu?c h?n trong th?ng 1/2025
GET /api/Search/appointments?fromDate=2025-01-01&toDate=2025-01-31

# K?t h?p
GET /api/Search/appointments?doctorId=2&status=2&fromDate=2025-01-01
```

### 3. T?m ki?m ph?ng kh?m

**Endpoint**: `GET /api/Search/clinics`

**Query Parameters**:
- `name`: T?n ph?ng kh?m
- `isActive`: true/false

**Example**:
```
GET /api/Search/clinics?name=?a khoa&isActive=true
```

---

## Reports & Statistics

### 1. Th?ng k? b?c s?

**Endpoint**: `GET /api/Reports/doctors`

**Query Parameters**:
- `doctorId`: ID b?c s? (optional, n?u kh?ng c? s? l?y t?t c?)
- `fromDate`: Ng?y b?t ??u (YYYY-MM-DD)
- `toDate`: Ng?y k?t th?c (YYYY-MM-DD)

**Example**:
```
GET /api/Reports/doctors?doctorId=2&fromDate=2025-01-01&toDate=2025-01-31
```

**Response** (200 OK):
```json
[
  {
    "doctorId": 2,
    "doctorName": "BS. Nguy?n V?n A",
    "totalAppointments": 25,
    "completedAppointments": 20,
    "cancelledAppointments": 3,
    "pendingAppointments": 2,
    "totalRevenue": 10000000,
    "avgRating": 4.80,
    "reviewCount": 100
  }
]
```

### 2. Th?ng k? ph?ng kh?m

**Endpoint**: `GET /api/Reports/clinics`

**Query Parameters**:
- `clinicId`: ID ph?ng kh?m (optional)
- `fromDate`: Ng?y b?t ??u
- `toDate`: Ng?y k?t th?c

**Example**:
```
GET /api/Reports/clinics?clinicId=1&fromDate=2025-01-01&toDate=2025-01-31
```

**Response** (200 OK):
```json
[
  {
    "clinicId": 1,
    "clinicName": "Ph?ng kh?m ?a khoa Trung T?m",
    "totalDoctors": 2,
    "totalAppointments": 50,
    "completedAppointments": 40,
    "totalRevenue": 20000000
  }
]
```

### 3. Th?ng k? tr?ng th?i cu?c h?n

**Endpoint**: `GET /api/Reports/appointments/status-counts`

**Query Parameters**:
- `fromDate`: Ng?y b?t ??u
- `toDate`: Ng?y k?t th?c

**Example**:
```
GET /api/Reports/appointments/status-counts?fromDate=2025-01-01&toDate=2025-01-31
```

**Response** (200 OK):
```json
{
  "1": 15,
  "2": 30,
  "3": 5,
  "4": 50
}
```

Keys: 1=Pending, 2=Confirmed, 3=Cancelled, 4=Completed

---

## OData Queries

BookingAPI h? tr? OData v4 protocol cho advanced querying.

**Base URL**: `/odata`

### Available Entity Sets

- `/odata/Users`
- `/odata/DoctorProfiles`
- `/odata/PatientProfiles`
- `/odata/Appointments`
- `/odata/Clinics`
- `/odata/Specialties`
- `/odata/DoctorTimeSlots`
- `/odata/Reviews`

### OData Query Options

#### 1. $filter (L?c d? li?u)

```
# B?c s? c? rating > 4.5
GET /odata/DoctorProfiles?$filter=AvgRating gt 4.5

# Cu?c h?n ?? x?c nh?n
GET /odata/Appointments?$filter=Status eq 2

# Slots c?n tr?ng ng?y mai
GET /odata/DoctorTimeSlots?$filter=Status eq 1 and SlotDate eq 2025-01-03

# K?t h?p ?i?u ki?n
GET /odata/DoctorProfiles?$filter=IsAccepting eq true and AvgRating ge 4.0
```

**Operators**:
- `eq` (equals), `ne` (not equals)
- `gt` (greater than), `ge` (greater or equal)
- `lt` (less than), `le` (less or equal)
- `and`, `or`, `not`
- `contains(field, 'value')`

#### 2. $select (Ch?n fields c? th?)

```
# Ch? l?y UserId, FullName, Email
GET /odata/Users?$select=UserId,FullName,Email

# K?t h?p v?i filter
GET /odata/Users?$filter=Role eq 2&$select=UserId,FullName,Email
```

#### 3. $expand (Include related entities)

```
# B?c s? k?m User v? Clinic
GET /odata/DoctorProfiles?$expand=User,Clinic

# Cu?c h?n k?m Patient, Doctor, Slot
GET /odata/Appointments?$expand=Patient,Doctor,Slot

# Nested expand (max depth 3)
GET /odata/Appointments?$expand=Patient($expand=User),Doctor($expand=User,Clinic)
```

#### 4. $orderby (S?p x?p)

```
# S?p x?p b?c s? theo rating gi?m d?n
GET /odata/DoctorProfiles?$orderby=AvgRating desc

# S?p x?p cu?c h?n theo ng?y t?o
GET /odata/Appointments?$orderby=CreatedAt desc

# Multiple sorts
GET /odata/Appointments?$orderby=Status asc, CreatedAt desc
```

#### 5. $top v? $skip (Pagination)

```
# L?y 10 b?n ghi ??u
GET /odata/Users?$top=10

# Skip 20, l?y 10 (trang 3)
GET /odata/Users?$skip=20&$top=10

# V?i filter v? sort
GET /odata/DoctorProfiles?$filter=IsAccepting eq true&$orderby=AvgRating desc&$top=5
```

**Limitation**: Max $top = 100

#### 6. $count (??m s? l??ng)

```
# ??m t?ng s? users
GET /odata/Users/$count

# ??m users active
GET /odata/Users/$count?$filter=IsActive eq true

# ??m cu?c h?n completed
GET /odata/Appointments/$count?$filter=Status eq 4
```

### Complex OData Examples

#### Example 1: T?m b?c s? ch?t l??ng cao
```
GET /odata/DoctorProfiles
  ?$filter=IsAccepting eq true and AvgRating gt 4.5
  &$expand=User,Clinic,DoctorSpecialties($expand=Specialty)
  &$orderby=AvgRating desc,ReviewCount desc
  &$top=10
```

#### Example 2: L?ch h?n c?a b?nh nh?n
```
GET /odata/Appointments
  ?$filter=PatientId eq 4
  &$expand=Doctor($expand=User,Clinic),Slot
  &$orderby=Slot/SlotDate desc,Slot/StartTime desc
  &$select=AppointmentId,Status,Reason
```

#### Example 3: Slots kh? d?ng
```
GET /odata/DoctorTimeSlots
  ?$filter=DoctorId eq 2 and Status eq 1 and SlotDate ge 2025-01-02
  &$expand=Doctor($expand=User)
  &$orderby=SlotDate,StartTime
```

#### Example 4: Reviews cao
```
GET /odata/Reviews
  ?$filter=Rating ge 4
  &$expand=Doctor($expand=User),Patient($expand=User),Appointment
  &$orderby=Rating desc,CreatedAt desc
  &$top=20
```

---

## Error Handling

### HTTP Status Codes

| Code | Meaning | When |
|------|---------|------|
| 200 | OK | Successful GET, PUT |
| 201 | Created | Successful POST |
| 204 | No Content | Successful DELETE |
| 400 | Bad Request | Invalid input, validation error |
| 401 | Unauthorized | Invalid credentials |
| 403 | Forbidden | Insufficient permissions |
| 404 | Not Found | Resource not exists |
| 409 | Conflict | Duplicate resource |
| 500 | Internal Server Error | Unhandled exception |

### Error Response Format

#### Standard Error (400, 404, 409)
```json
{
  "message": "Slot is already fulled",
  "details": null
}
```

#### Validation Error (400)
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": ["The Email field is required."],
    "Password": ["The Password field must be at least 8 characters."]
  }
}
```

#### Server Error (500)
```json
{
  "message": "Internal server error",
  "error": "Exception details..."
}
```

### Common Error Messages

| Message | Cause | Solution |
|---------|-------|----------|
| "Email already exists" | Duplicate email registration | Use different email |
| "Invalid email or password" | Wrong credentials | Check login info |
| "Slot is not open" | Slot fulled or cancelled | Choose another slot |
| "Appointment not found" | Invalid appointment ID | Check ID |
| "Doctor is not accepting appointments" | Doctor set IsAccepting=false | Choose another doctor |
| "Patient already booked this slot" | Duplicate booking | Choose another slot |
| "Appointment must be completed to review" | Review before completion | Wait for completion |

---

## Tips & Best Practices

### 1. Pagination
Lu?n s? d?ng pagination cho danh s?ch l?n:
```
GET /api/Reviews/doctor/2?page=1&size=20
```

### 2. Use OData for Complex Queries
Thay v? nhi?u API calls, d?ng OData:
```
# Bad: Multiple calls
GET /api/Doctors/2
GET /api/Clinics/1
GET /api/Specialties?doctorId=2

# Good: Single OData query
GET /odata/DoctorProfiles/2?$expand=User,Clinic,DoctorSpecialties($expand=Specialty)
```

### 3. Select Only Needed Fields
```
# Bad: Get all fields
GET /odata/Users

# Good: Select specific fields
GET /odata/Users?$select=UserId,FullName,Email
```

### 4. Filter Server-Side
```
# Bad: Get all, filter client-side
GET /api/Appointments
# then filter in client code

# Good: Filter server-side
GET /api/Appointments?status=2&doctorId=2
```

### 5. Error Handling
Lu?n ki?m tra HTTP status code v? parse error message:
```javascript
try {
  const response = await fetch('/api/Appointments/book', {
    method: 'POST',
    body: JSON.stringify(data)
  });
  
  if (!response.ok) {
    const error = await response.json();
    console.error('Error:', error.message);
  }
} catch (err) {
  console.error('Network error:', err);
}
```

---

## Testing v?i Swagger UI

1. M? `https://localhost:7xxx/swagger`
2. Ch?n endpoint mu?n test
3. Click **"Try it out"**
4. Nh?p parameters/body
5. Click **"Execute"**
6. Xem Response

---

## Changelog

### Version 1.0 (Current)
- ? User management (register, login, CRUD)
- ? Doctor & Patient profiles
- ? Appointment booking workflow
- ? Time slot management
- ? Review system
- ? Search & filter
- ? Reports & statistics
- ? OData support
- ? JWT authentication (TODO)
- ? Email notifications (TODO)
- ? Payment integration (TODO)

---

**Last Updated**: January 2025  
**API Version**: 1.0  
**Base URL**: `https://localhost:7xxx`

For complete documentation, see [DOCUMENTATION.md](DOCUMENTATION.md)
