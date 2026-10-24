using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class BookingsController : Controller
{
    private readonly HospitalDbContext _db;

    public BookingsController(HospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int? departmentId, string? status)
    {
        var query = _db.Bookings
            .Include(x => x.Doctor)
            .Include(x => x.Department)
            .AsQueryable();

        if (departmentId.HasValue)
            query = query.Where(x => x.DepartmentId == departmentId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);

        ViewBag.Departments = new SelectList(
            await _db.Departments.OrderBy(x => x.Name).ToListAsync(),
            "DepartmentId",
            "Name",
            departmentId);

        ViewBag.DepartmentId = departmentId;
        ViewBag.Status = status;

        return View(await query.OrderByDescending(x => x.AppointmentDate).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadOptionsAsync();
        return View(new Booking { AppointmentDate = DateTime.Now.AddDays(1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Booking model)
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }

        _db.Bookings.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Appointment created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var booking = await _db.Bookings.FindAsync(id);
        if (booking is null)
            return NotFound();

        var allowedStatuses = new[] { "Scheduled", "Completed", "Cancelled" };
        if (allowedStatuses.Contains(status))
        {
            booking.Status = status;
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadOptionsAsync()
    {
        ViewBag.Doctors = new SelectList(
            await _db.Doctors
                .Where(x => x.IsAvailable)
                .OrderBy(x => x.FullName)
                .ToListAsync(),
            "DoctorId",
            "FullName");

        ViewBag.Departments = new SelectList(
            await _db.Departments.OrderBy(x => x.Name).ToListAsync(),
            "DepartmentId",
            "Name");
    }
}
