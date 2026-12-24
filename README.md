# Hospital Appointment System (ASP.NET Core MVC)

## Quick Run (3 Steps)
1. Copy your images into `wwwroot/`:
   - `wwwroot/favicon.png` (Icon2)
   - `wwwroot/images/cover1.png` (Cover1)
   - `wwwroot/images/cover2.png` (Cover2)
   - `wwwroot/images/hospital-icon.png` (Icon)
   - `wwwroot/images/hospital-building-icon.png` (Icon2)
   - `wwwroot/images/doctors/doctor1.jpg` ... `doctor6.jpg` (Doctor1..Doctor6)
2. Open `HospitalAppointmentSystem.csproj` in Visual Studio 2022/2026 and press **F5** (or run `dotnet run` in terminal).
   - `db.Database.EnsureCreated()` in `Program.cs` will automatically create the LocalDB database, tables, unique index, and seed the 6 doctors on first launch.
