using HospitalAppointmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Appointment>()
            .HasIndex(a => new { a.DoctorId, a.AppointmentDate, a.AppointmentTime })
            .IsUnique();

        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Name = "Dr. Ahmed Hassan", Specialization = "Cardiology", ImageUrl = "/images/doctors/doctor1.jpg" },
            new Doctor { Id = 2, Name = "Dr. Tariq Mansour", Specialization = "Dermatology", ImageUrl = "/images/doctors/doctor2.jpg" },
            new Doctor { Id = 3, Name = "Dr. Karim Samir", Specialization = "Orthopedics", ImageUrl = "/images/doctors/doctor3.jpg" },
            new Doctor { Id = 4, Name = "Dr. Omar Khaled", Specialization = "Pediatrics", ImageUrl = "/images/doctors/doctor4.jpg" },
            new Doctor { Id = 5, Name = "Dr. Youssef Nabil", Specialization = "Neurology", ImageUrl = "/images/doctors/doctor5.jpg" },
            new Doctor { Id = 6, Name = "Dr. Hany Adel", Specialization = "Ophthalmology", ImageUrl = "/images/doctors/doctor6.jpg" }
        );
    }
}
