using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.ViewModels;

public class DoctorsIndexViewModel
{
    public List<Doctor> Doctors { get; set; } = new();
    public string? SearchName { get; set; }
    public string? Specialization { get; set; }
    public List<string> Specializations { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
}
