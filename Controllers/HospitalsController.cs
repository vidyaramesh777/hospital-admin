using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Services;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class HospitalsController : Controller
{
    private readonly HospitalDbContext _db;
    private readonly IPasswordService _passwords;
    public HospitalsController(HospitalDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    public async Task<IActionResult> Index() =>
        View(await _db.Hospitals.OrderBy(x => x.HospitalName).ToListAsync());

    [HttpGet]
    public IActionResult Create() => View(new Hospital());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Hospital model)
    {
        if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 8)
            ModelState.AddModelError(nameof(model.Password), "A password of at least 8 characters is required.");
        if (await _db.Hospitals.AnyAsync(x => x.Username == model.Username.Trim()))
            ModelState.AddModelError(nameof(model.Username), "That username is already in use.");
        if (!ModelState.IsValid) return View(model);
        model.Username = model.Username.Trim();
        model.Password = _passwords.HashPassword(model.Password);
        _db.Hospitals.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Hospital added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var hospital = await _db.Hospitals.FindAsync(id);
        if (hospital is null) return NotFound();
        hospital.Password = string.Empty;
        return View(hospital);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Hospital model)
    {
        if (!string.IsNullOrEmpty(model.Password) && model.Password.Length < 8)
            ModelState.AddModelError(nameof(model.Password), "Password must be at least 8 characters.");
        if (!ModelState.IsValid) return View(model);
        var hospital = await _db.Hospitals.FindAsync(model.HospitalId);
        if (hospital is null) return NotFound();
        if (await _db.Hospitals.AnyAsync(x => x.HospitalId != model.HospitalId && x.Username == model.Username.Trim()))
        {
            ModelState.AddModelError(nameof(model.Username), "That username is already in use.");
            return View(model);
        }
        hospital.HospitalName = model.HospitalName;
        hospital.Address = model.Address;
        hospital.Place = model.Place;
        hospital.District = model.District;
        hospital.Phone = model.Phone;
        hospital.Email = model.Email;
        hospital.Username = model.Username.Trim();
        if (!string.IsNullOrWhiteSpace(model.Password))
            hospital.Password = _passwords.HashPassword(model.Password);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Hospital updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}
