using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class DepartmentsController : Controller
{
    private readonly HospitalDbContext _db;
    public DepartmentsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Departments.Include(x => x.Hospital).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.DepartmentName.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.DepartmentName).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadHospitalsAsync();
        return View(new Department());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department model)
    {
        if (model.HospitalId is null)
            ModelState.AddModelError(nameof(model.HospitalId), "Select a hospital for this department.");
        if (!ModelState.IsValid)
        {
            await LoadHospitalsAsync();
            return View(model);
        }
        _db.Departments.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Department added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department is null) return NotFound();
        await LoadHospitalsAsync();
        return View(department);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Department model)
    {
        if (model.HospitalId is null)
            ModelState.AddModelError(nameof(model.HospitalId), "Select a hospital for this department.");
        if (!ModelState.IsValid)
        {
            await LoadHospitalsAsync();
            return View(model);
        }
        var department = await _db.Departments.FindAsync(model.DepartmentId);
        if (department is null) return NotFound();
        department.DepartmentName = model.DepartmentName;
        department.HospitalId = model.HospitalId;
        department.Description = model.Description;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Department updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadHospitalsAsync()
    {
        ViewBag.Hospitals = new SelectList(
            await _db.Hospitals.OrderBy(x => x.HospitalName).ToListAsync(),
            "HospitalId", "HospitalName");
    }
}
