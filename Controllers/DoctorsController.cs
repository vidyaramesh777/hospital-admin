using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Services;

namespace HospitalManagement.Controllers;

[RequireLogin]
public class DoctorsController : Controller
{
    private readonly HospitalDbContext _db;
    private readonly IPasswordService _passwords;

    public DoctorsController(HospitalDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Doctors.Include(x => x.Department).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.DoctorName.Contains(search) ||
                x.Qualification.Contains(search) ||
                x.Specialization.Contains(search) ||
                (x.Department != null && x.Department.DepartmentName.Contains(search)));
        }

        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.DoctorName).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDepartmentsAsync();
        return View(new Doctor());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Doctor model)
    {
        if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 8)
            ModelState.AddModelError(nameof(model.Password), "A temporary password of at least 8 characters is required.");
        if (await _db.Doctors.AnyAsync(x => x.Username == model.Username.Trim()))
            ModelState.AddModelError(nameof(model.Username), "That username is already in use.");
        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync();
            return View(model);
        }

        model.Username = model.Username.Trim();
        model.Password = _passwords.HashPassword(model.Password);
        _db.Doctors.Add(model);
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

        await LoadDepartmentsAsync();
        doctor.Password = string.Empty;
        return View(doctor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Doctor model)
    {
        if (!string.IsNullOrEmpty(model.Password) && model.Password.Length < 8)
            ModelState.AddModelError(nameof(model.Password), "Password must be at least 8 characters.");
        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync();
            return View(model);
        }

        var doctor = await _db.Doctors.FindAsync(model.DoctorId);
        if (doctor is null)
            return NotFound();
        if (await _db.Doctors.AnyAsync(x => x.DoctorId != model.DoctorId && x.Username == model.Username.Trim()))
        {
            ModelState.AddModelError(nameof(model.Username), "That username is already in use.");
            await LoadDepartmentsAsync();
            return View(model);
        }

        doctor.DepartmentId = model.DepartmentId;
        doctor.DoctorName = model.DoctorName;
        doctor.Gender = model.Gender;
        doctor.Qualification = model.Qualification;
        doctor.Specialization = model.Specialization;
        doctor.Experience = model.Experience;
        doctor.ConsultationFee = model.ConsultationFee;
        doctor.Phone = model.Phone;
        doctor.Email = model.Email;
        doctor.AvailableDetails = model.AvailableDetails;
        doctor.AvailableTime = model.AvailableTime;
        doctor.DepartmentId = model.DepartmentId;
        doctor.Username = model.Username;
        if (!string.IsNullOrWhiteSpace(model.Password))
            doctor.Password = _passwords.HashPassword(model.Password);

        await _db.SaveChangesAsync();

        TempData["Success"] = "Doctor updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDepartmentsAsync()
    {
        ViewBag.Departments = await _db.Departments
            .OrderBy(x => x.DepartmentName)
            .Select(x => new SelectListItem
            {
                Value = x.DepartmentId.ToString(),
                Text = x.DepartmentName
            })
            .ToListAsync();
    }
}
