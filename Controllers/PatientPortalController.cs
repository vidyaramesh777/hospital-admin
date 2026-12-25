using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using HospitalManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireRole("Patient")]
public class PatientPortalController : Controller
{
    private readonly HospitalDbContext _db;
    public PatientPortalController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Appointments()
    {
        var patientId = CurrentPatientId();
        return View(await _db.Appointments
            .Include(x => x.Hospital).Include(x => x.Department).Include(x => x.Doctor)
            .Where(x => x.PatientId == patientId)
            .OrderByDescending(x => x.AppointmentDate)
            .ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Book()
    {
        await LoadBookingOptionsAsync();
        return View(new AppointmentBookingViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(AppointmentBookingViewModel model)
    {
        var department = await _db.Departments
            .Include(x => x.Hospital)
            .FirstOrDefaultAsync(x => x.DepartmentId == model.DepartmentId);
        var doctor = await _db.Doctors.FirstOrDefaultAsync(x => x.DoctorId == model.DoctorId);

        if (department is null || department.HospitalId != model.HospitalId)
            ModelState.AddModelError(nameof(model.DepartmentId), "Select a department at the chosen hospital.");
        if (doctor is null || doctor.DepartmentId != model.DepartmentId)
            ModelState.AddModelError(nameof(model.DoctorId), "Select a doctor in the chosen department.");
        if (model.AppointmentDate.Date < DateTime.Today)
            ModelState.AddModelError(nameof(model.AppointmentDate), "Appointment date cannot be in the past.");

        if (doctor is not null && await _db.Appointments.AnyAsync(x =>
                x.DoctorId == doctor.DoctorId &&
                x.AppointmentDate == model.AppointmentDate.Date &&
                x.AppointmentTime == model.AppointmentTime &&
                x.Status != "Cancelled"))
            ModelState.AddModelError(nameof(model.AppointmentTime), "That time is already booked for this doctor.");

        if (!ModelState.IsValid)
        {
            await LoadBookingOptionsAsync();
            return View(model);
        }

        _db.Appointments.Add(new Appointment
        {
            PatientId = CurrentPatientId(),
            HospitalId = model.HospitalId,
            DepartmentId = model.DepartmentId,
            DoctorId = model.DoctorId,
            AppointmentDate = model.AppointmentDate.Date,
            AppointmentTime = model.AppointmentTime,
            BookingDate = DateTime.Now,
            Status = "Scheduled"
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Appointment booked successfully.";
        return RedirectToAction(nameof(Appointments));
    }

    public async Task<IActionResult> Prescriptions()
    {
        var patientId = CurrentPatientId();
        return View(await _db.Prescriptions
            .Include(x => x.Appointment).Include(x => x.Doctor)
            .Where(x => x.PatientId == patientId)
            .OrderByDescending(x => x.PrescriptionDate)
            .ToListAsync());
    }

    private int CurrentPatientId() =>
        HttpContext.Session.GetInt32("UserId")
        ?? throw new InvalidOperationException("Patient session is missing its user ID.");

    private async Task LoadBookingOptionsAsync()
    {
        ViewBag.Hospitals = new SelectList(
            await _db.Hospitals.OrderBy(x => x.HospitalName).ToListAsync(),
            "HospitalId", "HospitalName");
        ViewBag.Departments = new SelectList(
            await _db.Departments.Include(x => x.Hospital).OrderBy(x => x.DepartmentName).ToListAsync(),
            "DepartmentId", "DepartmentName");
        ViewBag.Doctors = new SelectList(
            await _db.Doctors.Include(x => x.Department).OrderBy(x => x.DoctorName).ToListAsync(),
            "DoctorId", "DoctorName");
    }
}
