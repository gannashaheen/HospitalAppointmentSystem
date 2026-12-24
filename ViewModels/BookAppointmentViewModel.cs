using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.ViewModels;

public class BookAppointmentViewModel
{
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string DoctorImageUrl { get; set; } = string.Empty;

    [Required(ErrorMessage = "Patient name is required.")]
    [StringLength(120)]
    public string PatientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a date.")]
    [DataType(DataType.Date)]
    public DateOnly AppointmentDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "Please select a time slot.")]
    public string AppointmentTime { get; set; } = string.Empty;

    public List<string> AvailableTimeSlots { get; set; } = new();
}
