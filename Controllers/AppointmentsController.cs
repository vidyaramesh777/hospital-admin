using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class AppointmentsController : Controller
{
    private readonly HospitalDbContext _db;
    public AppointmentsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var appointments = await _db.Appointments
            .Include(x => x.Patient).Include(x => x.Department).Include(x => x.Doctor)
            .OrderByDescending(x => x.AppointmentDate).ToListAsync();
        return View(appointments);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadOptionsAsync();
        return View(new Appointment());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Appointment model)
    {
        if (model.AppointmentDate < DateTime.Today)
            ModelState.AddModelError(nameof(model.AppointmentDate), "Appointment date cannot be in the past.");
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }
        _db.Appointments.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Appointment created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var appointment = await _db.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();
        if (status is "Scheduled" or "Completed" or "Cancelled")
        {
            appointment.Status = status;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadOptionsAsync()
    {
        ViewBag.Patients = new SelectList(await _db.Patients.OrderBy(x => x.PatientName).ToListAsync(), "PatientId", "PatientName");
        ViewBag.Departments = new SelectList(await _db.Departments.OrderBy(x => x.DepartmentName).ToListAsync(), "DepartmentId", "DepartmentName");
        ViewBag.Doctors = new SelectList(await _db.Doctors.OrderBy(x => x.DoctorName).ToListAsync(), "DoctorId", "DoctorName");
    }
}
