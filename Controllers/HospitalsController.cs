using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class HospitalsController : Controller
{
    private readonly HospitalDbContext _db;
    public HospitalsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Hospitals.OrderBy(x => x.HospitalName).ToListAsync());

    [HttpGet]
    public IActionResult Create() => View(new Hospital());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Hospital model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Hospitals.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Hospital added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var hospital = await _db.Hospitals.FindAsync(id);
        return hospital is null ? NotFound() : View(hospital);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Hospital model)
    {
        if (!ModelState.IsValid) return View(model);
        var hospital = await _db.Hospitals.FindAsync(model.HospitalId);
        if (hospital is null) return NotFound();
        _db.Entry(hospital).CurrentValues.SetValues(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Hospital updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}
