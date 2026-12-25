using HospitalManagement.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

public class PublicController : Controller
{
    private readonly HospitalDbContext _db;
    public PublicController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Hospitals() =>
        View(await _db.Hospitals.OrderBy(x => x.HospitalName).ToListAsync());

    public async Task<IActionResult> Departments(int? hospitalId)
    {
        var query = _db.Departments.Include(x => x.Hospital).AsQueryable();
        if (hospitalId.HasValue)
            query = query.Where(x => x.HospitalId == hospitalId.Value);
        ViewBag.Hospitals = await _db.Hospitals.OrderBy(x => x.HospitalName).ToListAsync();
        ViewBag.HospitalId = hospitalId;
        return View(await query.OrderBy(x => x.DepartmentName).ToListAsync());
    }

    public async Task<IActionResult> Doctors(int? hospitalId, int? departmentId)
    {
        var query = _db.Doctors.Include(x => x.Department).ThenInclude(x => x!.Hospital).AsQueryable();
        if (hospitalId.HasValue)
            query = query.Where(x => x.Department != null && x.Department.HospitalId == hospitalId.Value);
        if (departmentId.HasValue)
            query = query.Where(x => x.DepartmentId == departmentId.Value);
        ViewBag.Hospitals = await _db.Hospitals.OrderBy(x => x.HospitalName).ToListAsync();
        ViewBag.HospitalId = hospitalId;
        ViewBag.DepartmentId = departmentId;
        return View(await query.OrderBy(x => x.DoctorName).ToListAsync());
    }
}
