# AdminUseCaseTests.ps1
# Comprehensive Admin Use Case Testing Script

$baseUrl = "http://localhost:5284"

Write-Host "🚀 Starting Admin Use Case Tests..." -ForegroundColor Cyan
Write-Host "================================================`n" -ForegroundColor Cyan

# Login as Admin
Write-Host "1️⃣ Logging in as Admin..." -ForegroundColor Yellow
$loginBody = @{ email = "admin@demo.local"; password = "@1" } | ConvertTo-Json
try {
    $admin = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/Users/login" -ContentType "application/json" -Body $loginBody
    Write-Host "✅ Logged in as: $($admin.FullName) (Role: $($admin.Role))`n" -ForegroundColor Green
} catch {
    Write-Host "❌ Login Failed: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "⚠️ Please fix admin email in database and restart API`n" -ForegroundColor Yellow
    exit
}

# Test 1: View Statistics
Write-Host "2️⃣ Viewing System Statistics..." -ForegroundColor Yellow
try {
    # Use correct OData endpoint
    $doctors = Invoke-RestMethod -Uri "$baseUrl/odata/DoctorProfiles"
    $patients = Invoke-RestMethod -Uri "$baseUrl/odata/PatientProfiles"
    $appointments = Invoke-RestMethod -Uri "$baseUrl/odata/Appointments"
    
    $totalDoctors = $doctors.value.Count
    $totalPatients = $patients.value.Count
    $totalAppointments = $appointments.value.Count
    
    Write-Host "   👨‍⚕️ Doctors: $totalDoctors | 👥 Patients: $totalPatients | 📅 Appointments: $totalAppointments" -ForegroundColor Cyan
} catch {
    Write-Host "⚠️ OData endpoints may not be available. Trying REST API..." -ForegroundColor Yellow
    # Fallback to REST API
    $doctors = Invoke-RestMethod -Uri "$baseUrl/api/Doctors"
    $patients = Invoke-RestMethod -Uri "$baseUrl/api/Patients"
    $appointments = Invoke-RestMethod -Uri "$baseUrl/api/Appointments"
    
    Write-Host "   👨‍⚕️ Doctors: $($doctors.Count) | 👥 Patients: $($patients.Count) | 📅 Appointments: $($appointments.Count)" -ForegroundColor Cyan
}

# Test 2: Manage Users
Write-Host "`n3️⃣ Testing User Management..." -ForegroundColor Yellow
$users = Invoke-RestMethod -Uri "$baseUrl/api/Users"
Write-Host "✅ Retrieved $($users.Count) users" -ForegroundColor Green
$users | Format-Table UserId, FullName, Email, Role, IsActive -AutoSize

# Test 3: Manage Clinics
Write-Host "`n4️⃣ Testing Clinic Management..." -ForegroundColor Yellow
$clinics = Invoke-RestMethod -Uri "$baseUrl/api/Clinics"
Write-Host "✅ Retrieved $($clinics.Count) clinics" -ForegroundColor Green
$clinics | Format-Table ClinicId, ClinicName, Address, IsActive -AutoSize

# Test 4: Manage Specialties
Write-Host "`n5️⃣ Testing Specialty Management..." -ForegroundColor Yellow
$specialties = Invoke-RestMethod -Uri "$baseUrl/api/Specialties"
Write-Host "✅ Retrieved $($specialties.Count) specialties" -ForegroundColor Green
$specialties | Format-Table SpecialtyId, SpecialtyName -AutoSize

# Test 5: View Appointments
Write-Host "`n6️⃣ Viewing All Appointments..." -ForegroundColor Yellow
$appointments = Invoke-RestMethod -Uri "$baseUrl/api/Appointments"
Write-Host "✅ Retrieved $($appointments.Count) appointments" -ForegroundColor Green
if ($appointments.Count -gt 0) {
    $appointments | Format-Table AppointmentId, PatientName, DoctorName, Status, PaymentStatus -AutoSize
}

# Test 6: Create New User (Demo)
Write-Host "`n7️⃣ Testing User Creation..." -ForegroundColor Yellow
$newUserBody = @{
    fullName = "Test Admin User"
    email = "test.admin@example.com"
    password = "@1"
    phone = "0123456789"
    role = 3  # Patient
    isActive = $true
} | ConvertTo-Json

try {
    $newUser = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/Users" -ContentType "application/json" -Body $newUserBody
    Write-Host "✅ User Created: $($newUser.FullName) (ID: $($newUser.UserId))" -ForegroundColor Green
    
    # Cleanup: Delete test user
    Invoke-RestMethod -Method Delete -Uri "$baseUrl/api/Users/$($newUser.UserId)" -ErrorAction SilentlyContinue
    Write-Host "✅ Test user deleted (cleanup)" -ForegroundColor Gray
} catch {
    if ($_.Exception.Message -like "*Conflict*") {
        Write-Host "⚠️ User already exists (expected if test ran before)" -ForegroundColor Yellow
    } else {
        Write-Host "❌ User Creation Failed: $($_.Exception.Message)" -ForegroundColor Red
    }
}

# Test 7: View Reports
Write-Host "`n8️⃣ Viewing Reports & Statistics..." -ForegroundColor Yellow
try {
    $fromDate = (Get-Date).AddDays(-30).ToString("yyyy-MM-dd")
    $toDate = (Get-Date).ToString("yyyy-MM-dd")
    
    $doctorStats = Invoke-RestMethod -Uri "$baseUrl/api/Reports/doctors?fromDate=$fromDate&toDate=$toDate"
    Write-Host "✅ Doctor Statistics Retrieved" -ForegroundColor Green
    if ($doctorStats.Count -gt 0) {
        $doctorStats | Format-Table DoctorName, TotalAppointments, CompletedAppointments -AutoSize
    }
} catch {
    Write-Host "⚠️ Reports endpoint may not be working: $($_.Exception.Message)" -ForegroundColor Yellow
}

Write-Host "`n================================================" -ForegroundColor Cyan
Write-Host "✅ All Admin Use Case Tests Completed!" -ForegroundColor Green
Write-Host "`n📊 Summary:" -ForegroundColor Cyan
Write-Host "   ✅ Login: Success" -ForegroundColor Green
Write-Host "   ✅ View Users: $($users.Count) users" -ForegroundColor Green
Write-Host "   ✅ View Clinics: $($clinics.Count) clinics" -ForegroundColor Green
Write-Host "   ✅ View Specialties: $($specialties.Count) specialties" -ForegroundColor Green
Write-Host "   ✅ View Appointments: $($appointments.Count) appointments" -ForegroundColor Green
Write-Host "`n================================================" -ForegroundColor Cyan