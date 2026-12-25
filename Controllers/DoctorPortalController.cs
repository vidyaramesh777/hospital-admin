using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using HospitalManagement.Services;
using HospitalManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireRole("Doctor")]
public class DoctorPortalController : Controller
{
    private readonly HospitalDbContext _db;
    private readonly IPasswordService _passwords;

    public DoctorPortalController(HospitalDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    public async Task<IActionResult> Index()
    {
        var doctorId = CurrentDoctorId();
        var today = DateTime.Today;
        return View(await _db.Appointments
            .Include(x => x.Patient).Include(x => x.Department)
            .Where(x => x.DoctorId == doctorId && x.AppointmentDate >= today && x.Status != "Cancelled")
            .OrderBy(x => x.AppointmentDate).ThenBy(x => x.AppointmentTime)
            .ToListAsync());
    }

    public async Task<IActionResult> Prescriptions()
    {
        var doctorId = CurrentDoctorId();
        return View(await _db.Prescriptions
            .Include(x => x.Appointment).Include(x => x.Patient)
            .Where(x => x.DoctorId == doctorId)
            .OrderByDescending(x => x.PrescriptionDate)
            .ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> AddPrescription(int appointmentId)
    {
        var appointment = await FindAppointmentAsync(appointmentId);
        if (appointment is null)
            return NotFound();
        ViewBag.PatientName = appointment.Patient?.PatientName;
        ViewBag.AppointmentDate = appointment.AppointmentDate;
        return View(new Prescription
        {
            AppointmentId = appointment.AppointmentId,
            PatientId = appointment.PatientId,
            DoctorId = CurrentDoctorId()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPrescription(Prescription model)
    {
        var appointment = await FindAppointmentAsync(model.AppointmentId);
        if (appointment is null)
            return NotFound();

        model.PatientId = appointment.PatientId;
        model.DoctorId = CurrentDoctorId();
        model.PrescriptionDate = DateTime.Now;
        ModelState.Remove(nameof(model.PatientId));
        ModelState.Remove(nameof(model.DoctorId));
        if (!ModelState.IsValid)
        {
            ViewBag.PatientName = appointment.Patient?.PatientName;
            ViewBag.AppointmentDate = appointment.AppointmentDate;
            return View(model);
        }

        _db.Prescriptions.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Prescription saved.";
        return RedirectToAction(nameof(Prescriptions));
    }

    public async Task<IActionResult> SearchPatients(string? search)
    {
        ViewBag.Search = search;
        var query = _db.Appointments
            .Include(x => x.Patient)
            .Where(x => x.DoctorId == CurrentDoctorId())
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            var hasAppointmentId = int.TryParse(term, out var appointmentId);
            query = query.Where(x =>
                x.Patient!.PatientName.Contains(term) ||
                x.Patient.Phone.Contains(term) ||
                (hasAppointmentId && x.AppointmentId == appointmentId));
        }
        return View(await query.OrderByDescending(x => x.AppointmentDate).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> ChangePassword()
    {
        var doctor = await _db.Doctors.FindAsync(CurrentDoctorId());
        return doctor is null ? NotFound() : View(new DoctorPasswordViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(DoctorPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        var doctor = await _db.Doctors.FindAsync(CurrentDoctorId());
        if (doctor is null)
            return NotFound();
        if (!_passwords.VerifyPassword(model.CurrentPassword, doctor.Password))
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Current password is incorrect.");
            return View(model);
        }
        doctor.Password = _passwords.HashPassword(model.NewPassword);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Password updated.";
        return RedirectToAction(nameof(Index));
    }

    private int CurrentDoctorId() =>
        HttpContext.Session.GetInt32("UserId")
        ?? throw new InvalidOperationException("Doctor session is missing its user ID.");

    private Task<Appointment?> FindAppointmentAsync(int appointmentId) =>
        _db.Appointments
            .Include(x => x.Patient)
            .FirstOrDefaultAsync(x =>
                x.AppointmentId == appointmentId &&
                x.DoctorId == CurrentDoctorId() &&
                x.Status != "Cancelled");
}
