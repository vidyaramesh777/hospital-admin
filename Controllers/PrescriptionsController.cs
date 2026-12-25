using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class PrescriptionsController : Controller
{
    private readonly HospitalDbContext _db;
    public PrescriptionsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Prescriptions
            .Include(x => x.Patient).Include(x => x.Doctor).Include(x => x.Appointment)
            .OrderByDescending(x => x.PrescriptionDate).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadOptionsAsync();
        return View(new Prescription());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Prescription model)
    {
        var appointment = await _db.Appointments.FindAsync(model.AppointmentId);
        if (appointment is null)
            ModelState.AddModelError(nameof(model.AppointmentId), "Select a valid appointment.");
        else
        {
            model.PatientId = appointment.PatientId;
            model.DoctorId = appointment.DoctorId;
        }
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }
        _db.Prescriptions.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Prescription created successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadOptionsAsync()
    {
        ViewBag.Appointments = new SelectList(await _db.Appointments.OrderByDescending(x => x.AppointmentId).ToListAsync(), "AppointmentId", "AppointmentId");
    }
}
