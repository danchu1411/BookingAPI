# OData Implementation for BookingAPI

This document describes the OData implementation added to the BookingAPI system.

## Overview

OData (Open Data Protocol) has been integrated into the BookingAPI to provide advanced querying capabilities including filtering, sorting, paging, and expansion of related entities.

## Configuration

### 1. NuGet Package Added

- `Microsoft.AspNetCore.OData` version 8.0.11

### 2. Program.cs Configuration

- Added OData services with query options: Select, Filter, OrderBy, Expand, Count
- Set maximum top limit to 100 records
- Configured entity sets for all business objects
- Added OData route components with `/odata` prefix

### 3. Entity Sets Configured

- **Users**: Users with DoctorProfile and PatientProfile relationships
- **DoctorProfiles**: Doctor profiles with Doctor, Clinic, and DoctorSpecialties relationships
- **PatientProfiles**: Patient profiles with Patient relationships
- **Appointments**: Appointments with Patient, Doctor, and Slot relationships
- **Clinics**: Clinics with DoctorProfiles relationships
- **Specialties**: Specialties with DoctorSpecialties relationships
- **DoctorSpecialties**: Doctor specialties with Doctor and Specialty relationships
- **DoctorTimeSlots**: Time slots with Doctor relationships
- **Reviews**: Reviews with Doctor, Patient, and Appointment relationships

## OData Endpoints

### Main OData Controller

The OData endpoints provide standard OData functionality:

- `GET /odata/Users` - Query users
- `GET /odata/DoctorProfiles` - Query doctor profiles
- `GET /odata/PatientProfiles` - Query patient profiles
- `GET /odata/Appointments` - Query appointments
- `GET /odata/Clinics` - Query clinics
- `GET /odata/Specialties` - Query specialties
- `GET /odata/DoctorSpecialties` - Query doctor specialties
- `GET /odata/DoctorTimeSlots` - Query time slots
- `GET /odata/Reviews` - Query reviews

### Individual Controller OData Endpoints

Each controller also has OData-specific endpoints:

- `GET /api/Users/odata` - OData query for users
- `GET /api/Appointments/odata` - OData query for appointments

## Query Capabilities

### Supported OData Query Options

1. **$filter** - Filter results based on conditions

   ```
   GET /odata/Users?$filter=IsActive eq true
   GET /odata/Users?$filter=contains(Email,'demo')
   GET /odata/Appointments?$filter=Status eq 2
   GET /odata/Appointments?$filter=CreatedAt ge 2025-01-01T00:00:00Z
   ```

2. **$orderby** - Sort results

   ```
   GET /odata/Users?$orderby=CreatedAt desc
   GET /odata/Appointments?$orderby=CreatedAt desc, Status asc
   ```

3. **$top** - Limit number of results (max 100)

   ```
   GET /odata/Users?$top=10
   GET /odata/Appointments?$top=5
   ```

4. **$skip** - Skip number of results for paging

   ```
   GET /odata/Users?$skip=20&$top=10
   GET /odata/Appointments?$skip=10&$top=5
   ```

5. **$select** - Choose specific fields

   ```
   GET /odata/Users?$select=UserId,FullName,Email,Role
   GET /odata/Appointments?$select=AppointmentId,Status,CreatedAt
   ```

6. **$expand** - Include related entities (max depth 3)

   ```
   GET /odata/Users?$expand=DoctorProfile,PatientProfile
   GET /odata/Appointments?$expand=Patient,Doctor,Slot
   ```

7. **$count** - Get count of results
   ```
   GET /odata/Users/$count
   GET /odata/Users/$count?$filter=IsActive eq true
   GET /odata/Appointments/$count?$filter=Status eq 2
   ```

### Complex Query Examples

1. **Active users with doctor profiles, ordered by name, top 10:**

   ```
   GET /odata/Users?$filter=IsActive eq true&$expand=DoctorProfile&$orderby=FullName asc&$top=10
   ```

2. **Confirmed appointments with all related data, ordered by date, top 5:**

   ```
   GET /odata/Appointments?$filter=Status eq 2&$expand=Patient,Doctor,Slot&$orderby=CreatedAt desc&$top=5
   ```

3. **Available time slots for specific doctor:**

   ```
   GET /odata/DoctorTimeSlots?$filter=DoctorId eq 2 and Status eq 1&$expand=Doctor
   ```

4. **Reviews with high ratings:**
   ```
   GET /odata/Reviews?$filter=Rating ge 4&$expand=Doctor,Patient&$orderby=Rating desc
   ```

## Business Logic Integration

### User Management

- Filter users by role (Admin=1, Doctor=2, Patient=3)
- Filter active/inactive users
- Expand doctor or patient profiles
- Search by email or name

### Appointment Management

- Filter appointments by status (Pending=1, Confirmed=2, Cancelled=3, Completed=4)
- Filter by patient or doctor
- Filter by date range
- Expand related entities for complete information

### Doctor Management

- Filter doctors by specialty
- Filter accepting/non-accepting doctors
- Expand clinic and specialty information
- Filter by rating or experience

### Time Slot Management

- Filter available time slots (Status=1)
- Filter by doctor or date
- Expand doctor information
- Filter by time range

## Security Considerations

- Maximum expansion depth is limited to 3 levels
- Maximum any/all expression depth is limited to 3 levels
- Top limit is set to 100 records to prevent large data transfers
- All existing authentication and authorization mechanisms remain in place
- Sensitive data like passwords are excluded from OData responses

## Testing

Use the provided `OData_Test_Queries.http` file to test various OData query scenarios. The file contains examples of:

- Basic entity queries
- Filtering operations
- Sorting and paging
- Field selection
- Entity expansion
- Count queries
- Complex combined queries

## Benefits

1. **Flexible Querying**: Clients can request exactly the data they need
2. **Reduced Network Traffic**: Use $select to get only required fields
3. **Efficient Paging**: Built-in $top and $skip for pagination
4. **Rich Filtering**: Complex filtering expressions
5. **Related Data**: Expand related entities in single requests
6. **Standard Protocol**: Follows OData standards for interoperability
7. **Performance**: Optimized queries with proper indexing

## Migration Notes

- Existing REST API endpoints remain unchanged
- OData endpoints are additive and don't break existing functionality
- Both traditional REST and OData endpoints can be used simultaneously
- OData provides enhanced querying capabilities while maintaining backward compatibility
- Android app can be updated to use OData for more efficient data fetching

## Usage Examples for Android App

### Get User Profile with Doctor Information

```
GET /odata/Users?$filter=UserId eq 2&$expand=DoctorProfile
```

### Get Patient's Appointments

```
GET /odata/Appointments?$filter=PatientId eq 4&$expand=Doctor,Slot&$orderby=CreatedAt desc
```

### Search Available Time Slots

```
GET /odata/DoctorTimeSlots?$filter=DoctorId eq 2 and Status eq 1 and SlotDate ge 2025-01-01&$expand=Doctor
```

### Get Doctor Reviews

```
GET /odata/Reviews?$filter=DoctorId eq 2&$expand=Patient&$orderby=Rating desc&$top=10
```
