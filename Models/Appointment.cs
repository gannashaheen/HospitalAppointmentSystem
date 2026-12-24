using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string PatientName { get; set; } = string.Empty;

    [Required]
    public DateOnly AppointmentDate { get; set; }

    [Required]
    public TimeOnly AppointmentTime { get; set; }

    [Required]
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
}
