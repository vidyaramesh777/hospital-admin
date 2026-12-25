using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using HospitalManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class StaffController : Controller
{
    private readonly HospitalDbContext _db;
    private readonly IPasswordService _passwords;

    public StaffController(HospitalDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Staff.Include(x => x.Hospital).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.StaffName.Contains(search) || x.Role.Contains(search) || x.Phone.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.StaffName).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadHospitalsAsync();
        return View(new Staff());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Staff model)
    {
        if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 8)
            ModelState.AddModelError(nameof(model.Password), "A temporary password of at least 8 characters is required.");
        if (await _db.Staff.AnyAsync(x => x.Username == model.Username.Trim()))
            ModelState.AddModelError(nameof(model.Username), "That username is already in use.");
        if (!ModelState.IsValid)
        {
            await LoadHospitalsAsync();
            return View(model);
        }

        model.Username = model.Username.Trim();
        model.Password = _passwords.HashPassword(model.Password);
        _db.Staff.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Staff member added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var staff = await _db.Staff.FindAsync(id);
        if (staff is null) return NotFound();
        staff.Password = string.Empty;
        await LoadHospitalsAsync();
        return View(staff);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Staff model)
    {
        if (!string.IsNullOrEmpty(model.Password) && model.Password.Length < 8)
            ModelState.AddModelError(nameof(model.Password), "Password must be at least 8 characters.");
        if (!ModelState.IsValid)
        {
            await LoadHospitalsAsync();
            return View(model);
        }

        var staff = await _db.Staff.FindAsync(model.StaffId);
        if (staff is null) return NotFound();
        if (await _db.Staff.AnyAsync(x => x.StaffId != model.StaffId && x.Username == model.Username.Trim()))
        {
            ModelState.AddModelError(nameof(model.Username), "That username is already in use.");
            await LoadHospitalsAsync();
            return View(model);
        }
        staff.HospitalId = model.HospitalId;
        staff.StaffName = model.StaffName;
        staff.Role = model.Role;
        staff.Phone = model.Phone;
        staff.Email = model.Email;
        staff.Username = model.Username.Trim();
        if (!string.IsNullOrWhiteSpace(model.Password))
            staff.Password = _passwords.HashPassword(model.Password);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Staff member updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadHospitalsAsync() =>
        ViewBag.Hospitals = new SelectList(
            await _db.Hospitals.OrderBy(x => x.HospitalName).ToListAsync(),
            "HospitalId", "HospitalName");
}
