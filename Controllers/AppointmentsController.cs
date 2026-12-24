using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Models;
using HospitalAppointmentSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Controllers;

public class AppointmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AppointmentsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var appointments = await _context.Appointments
            .Include(a => a.Doctor)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentTime)
            .ToListAsync();

        return View(appointments);
    }

    [HttpGet]
    public async Task<IActionResult> Book(int doctorId)
    {
        var doctor = await _context.Doctors.FindAsync(doctorId);
        if (doctor == null) return NotFound();

        var vm = new BookAppointmentViewModel
        {
            DoctorId = doctor.Id,
            DoctorName = doctor.Name,
            Specialization = doctor.Specialization,
            DoctorImageUrl = doctor.ImageUrl,
            AppointmentDate = GetNextAvailableDate(),
            AvailableTimeSlots = GenerateTimeSlots()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookAppointmentViewModel vm)
    {
        vm.AvailableTimeSlots = GenerateTimeSlots();

        var doctor = await _context.Doctors.FindAsync(vm.DoctorId);
        if (doctor == null) return NotFound();

        vm.DoctorName = doctor.Name;
        vm.Specialization = doctor.Specialization;
        vm.DoctorImageUrl = doctor.ImageUrl;

        var dayOfWeek = vm.AppointmentDate.ToDateTime(TimeOnly.MinValue).DayOfWeek;
        if (dayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday)
        {
            ModelState.AddModelError(nameof(vm.AppointmentDate),
                "Appointments are only available from Sunday to Thursday.");
        }

        if (!TimeOnly.TryParse(vm.AppointmentTime, out var parsedTime) ||
            !vm.AvailableTimeSlots.Contains(parsedTime.ToString("hh:mm tt")))
        {
            ModelState.AddModelError(nameof(vm.AppointmentTime),
                "Please select a valid time slot between 9:00 AM and 4:30 PM.");
        }

        if (!ModelState.IsValid)
            return View(vm);

        bool isTaken = await _context.Appointments.AnyAsync(a =>
            a.DoctorId == vm.DoctorId &&
            a.AppointmentDate == vm.AppointmentDate &&
            a.AppointmentTime == parsedTime);

        if (isTaken)
        {
            ModelState.AddModelError(string.Empty,
                $"{doctor.Name} already has an appointment at {parsedTime:hh:mm tt} on {vm.AppointmentDate:dd/MM/yyyy}.");
            return View(vm);
        }

        var appointment = new Appointment
        {
            DoctorId = vm.DoctorId,
            PatientName = vm.PatientName.Trim(),
            AppointmentDate = vm.AppointmentDate,
            AppointmentTime = parsedTime
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Appointment booked successfully!";
        return RedirectToAction(nameof(Index));
    }

    private static List<string> GenerateTimeSlots()
    {
        var slots = new List<string>();
        var current = new TimeOnly(9, 0);
        var end = new TimeOnly(16, 30);

        while (current <= end)
        {
            slots.Add(current.ToString("hh:mm tt"));
            current = current.AddMinutes(30);
        }
        return slots;
    }

    private static DateOnly GetNextAvailableDate()
    {
        var date = DateOnly.FromDateTime(DateTime.Today);
        while (date.ToDateTime(TimeOnly.MinValue).DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday)
        {
            date = date.AddDays(1);
        }
        return date;
    }
}
