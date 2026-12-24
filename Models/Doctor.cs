using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [StringLength(255)]
    public string ImageUrl { get; set; } = "/images/doctors/doctor1.jpg";

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
