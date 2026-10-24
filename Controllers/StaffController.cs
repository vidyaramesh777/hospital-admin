using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class StaffController : Controller
{
    private readonly HospitalDbContext _db;

    public StaffController(HospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.StaffMembers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.FullName.Contains(search) ||
                x.Role.Contains(search));
        }

        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.FullName).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View(new Staff());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Staff model)
    {
        if (!ModelState.IsValid)
            return View(model);

        _db.StaffMembers.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Staff member added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var staff = await _db.StaffMembers.FindAsync(id);
        return staff is null ? NotFound() : View(staff);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Staff model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var staff = await _db.StaffMembers.FindAsync(model.StaffId);
        if (staff is null)
            return NotFound();

        staff.FullName = model.FullName;
        staff.Role = model.Role;
        staff.Phone = model.Phone;
        staff.Email = model.Email;
        staff.JoiningDate = model.JoiningDate;
        staff.IsActive = model.IsActive;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Staff member updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}
