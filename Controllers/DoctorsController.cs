using HospitalManagement.Data;
using HospitalManagement.Filters;
using HospitalManagement.Models;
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
        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync();
            return View(model);
        }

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
        return View(doctor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Doctor model)
    {
        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync();
            return View(model);
        }

        var doctor = await _db.Doctors.FindAsync(model.DoctorId);
        if (doctor is null)
            return NotFound();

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
        doctor.Password = model.Password;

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
