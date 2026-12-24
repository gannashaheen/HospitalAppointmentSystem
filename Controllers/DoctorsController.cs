using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Controllers;

public class DoctorsController : Controller
{
    private readonly ApplicationDbContext _context;
    private const int PageSize = 4;

    public DoctorsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? searchName, string? specialization, int page = 1)
    {
        var query = _context.Doctors.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchName))
            query = query.Where(d => d.Name.Contains(searchName.Trim()));

        if (!string.IsNullOrWhiteSpace(specialization))
            query = query.Where(d => d.Specialization == specialization);

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        var doctors = await query
            .OrderBy(d => d.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var specializations = await _context.Doctors
            .Select(d => d.Specialization)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();

        var vm = new DoctorsIndexViewModel
        {
            Doctors = doctors,
            SearchName = searchName,
            Specialization = specialization,
            Specializations = specializations,
            CurrentPage = page,
            TotalPages = totalPages
        };

        return View(vm);
    }
}
