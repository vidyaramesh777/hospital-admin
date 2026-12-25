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
        ViewBag.PatientCount = await _db.Patients.CountAsync();
        ViewBag.AppointmentCount = await _db.Appointments.CountAsync();
        ViewBag.PrescriptionCount = await _db.Prescriptions.CountAsync();
        ViewBag.DepartmentCount = await _db.Departments.CountAsync();

        var upcomingAppointments = await _db.Appointments
            .Include(x => x.Doctor)
            .Include(x => x.Department)
            .Include(x => x.Patient)
            .Where(x => x.AppointmentDate >= DateTime.Now)
            .OrderBy(x => x.AppointmentDate)
            .Take(5)
            .ToListAsync();

        return View(upcomingAppointments);
    }
}
