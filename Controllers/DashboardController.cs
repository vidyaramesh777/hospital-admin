using HospitalManagement.Data;
using HospitalManagement.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class DashboardController : Controller
{
    private readonly HospitalDbContext _db;

    public DashboardController(HospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.DoctorCount = await _db.Doctors.CountAsync();
        ViewBag.StaffCount = await _db.StaffMembers.CountAsync(x => x.IsActive);
        ViewBag.BookingCount = await _db.Bookings.CountAsync();
        ViewBag.AvailableDoctorCount = await _db.Doctors.CountAsync(x => x.IsAvailable);

        var upcomingBookings = await _db.Bookings
            .Include(x => x.Doctor)
            .Include(x => x.Department)
            .Where(x => x.AppointmentDate >= DateTime.Now)
            .OrderBy(x => x.AppointmentDate)
            .Take(5)
            .ToListAsync();

        return View(upcomingBookings);
    }
}
