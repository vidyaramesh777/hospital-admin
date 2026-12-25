using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Services;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class PatientsController : Controller
{
    private readonly HospitalDbContext _db;
    private readonly IPasswordService _passwords;
    public PatientsController(HospitalDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Patients.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.PatientName.Contains(search) || x.Phone.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.PatientName).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View(new Patient());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Patient model)
    {
        if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 8)
            ModelState.AddModelError(nameof(model.Password), "A temporary password of at least 8 characters is required.");
        if (await _db.Patients.AnyAsync(x => x.Username == model.Username.Trim()))
            ModelState.AddModelError(nameof(model.Username), "That username is already in use.");
        if (!ModelState.IsValid) return View(model);
        model.Username = model.Username.Trim();
        model.Password = _passwords.HashPassword(model.Password);
        _db.Patients.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Patient added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient is null) return NotFound();
        patient.Password = string.Empty;
        return View(patient);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Patient model)
    {
        if (!string.IsNullOrEmpty(model.Password) && model.Password.Length < 8)
            ModelState.AddModelError(nameof(model.Password), "Password must be at least 8 characters.");
        if (!ModelState.IsValid) return View(model);
        var patient = await _db.Patients.FindAsync(model.PatientId);
        if (patient is null) return NotFound();
        if (await _db.Patients.AnyAsync(x => x.PatientId != model.PatientId && x.Username == model.Username.Trim()))
        {
            ModelState.AddModelError(nameof(model.Username), "That username is already in use.");
            return View(model);
        }
        patient.PatientName = model.PatientName;
        patient.Gender = model.Gender;
        patient.Dob = model.Dob;
        patient.Phone = model.Phone;
        patient.Email = model.Email;
        patient.Address = model.Address;
        patient.BloodGroup = model.BloodGroup;
        patient.Username = model.Username.Trim();
        if (!string.IsNullOrWhiteSpace(model.Password))
            patient.Password = _passwords.HashPassword(model.Password);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Patient updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}
