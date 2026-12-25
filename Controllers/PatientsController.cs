using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class PatientsController : Controller
{
    private readonly HospitalDbContext _db;
    public PatientsController(HospitalDbContext db) => _db = db;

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
        if (!ModelState.IsValid) return View(model);
        _db.Patients.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Patient added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        return patient is null ? NotFound() : View(patient);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Patient model)
    {
        if (!ModelState.IsValid) return View(model);
        var patient = await _db.Patients.FindAsync(model.PatientId);
        if (patient is null) return NotFound();
        _db.Entry(patient).CurrentValues.SetValues(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Patient updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}
