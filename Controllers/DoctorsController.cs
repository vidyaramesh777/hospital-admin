using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using HospitalManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class DoctorsController : Controller
{
    private readonly HospitalDbContext _db;

    public DoctorsController(HospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Doctors.Include(x => x.Department).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.FullName.Contains(search) ||
                x.Qualification.Contains(search) ||
                (x.Department != null && x.Department.Name.Contains(search)));
        }

        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.FullName).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(await BuildViewModelAsync(new DoctorViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DoctorViewModel model)
    {
        if (!ModelState.IsValid)
            return View(await BuildViewModelAsync(model));

        var doctor = new Doctor
        {
            FullName = model.FullName,
            DepartmentId = model.DepartmentId,
            Qualification = model.Qualification,
            ExperienceYears = model.ExperienceYears,
            ConsultationFee = model.ConsultationFee,
            IsAvailable = model.IsAvailable,
            Phone = model.Phone,
            Email = model.Email
        };

        _db.Doctors.Add(doctor);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Doctor added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor is null)
            return NotFound();

        var model = new DoctorViewModel
        {
            DoctorId = doctor.DoctorId,
            FullName = doctor.FullName,
            DepartmentId = doctor.DepartmentId,
            Qualification = doctor.Qualification,
            ExperienceYears = doctor.ExperienceYears,
            ConsultationFee = doctor.ConsultationFee,
            IsAvailable = doctor.IsAvailable,
            Phone = doctor.Phone,
            Email = doctor.Email
        };

        return View(await BuildViewModelAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DoctorViewModel model)
    {
        if (!ModelState.IsValid)
            return View(await BuildViewModelAsync(model));

        var doctor = await _db.Doctors.FindAsync(model.DoctorId);
        if (doctor is null)
            return NotFound();

        doctor.FullName = model.FullName;
        doctor.DepartmentId = model.DepartmentId;
        doctor.Qualification = model.Qualification;
        doctor.ExperienceYears = model.ExperienceYears;
        doctor.ConsultationFee = model.ConsultationFee;
        doctor.IsAvailable = model.IsAvailable;
        doctor.Phone = model.Phone;
        doctor.Email = model.Email;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Doctor updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<DoctorViewModel> BuildViewModelAsync(DoctorViewModel model)
    {
        model.Departments = await _db.Departments
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.DepartmentId.ToString(),
                Text = x.Name
            })
            .ToListAsync();

        return model;
    }
}
