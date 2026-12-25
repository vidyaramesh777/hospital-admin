using Microsoft.EntityFrameworkCore;
using HospitalManagement.Models;
using HospitalManagement.Services;

namespace HospitalManagement.Data;

public class DatabaseSeeder
{
    private readonly HospitalDbContext _db;
    private readonly IPasswordService _passwords;
    public DatabaseSeeder(HospitalDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    public async Task SeedAsync()
    {
        await _db.Database.EnsureCreatedAsync();

        if (!await _db.Hospitals.AnyAsync())
        {
            _db.Hospitals.Add(new Hospital
            {
                HospitalName = "MediCare Hospital",
                Address = "Main Road",
                Place = "City",
                District = "District",
                Phone = "0000000000",
                Email = "info@medicare.local",
                Username = "admin",
                Password = _passwords.HashPassword("Admin@123")
            });
            await _db.SaveChangesAsync();
        }

        if (!await _db.Departments.AnyAsync())
        {
            var hospitalId = await _db.Hospitals.Select(x => x.HospitalId).FirstAsync();
            _db.Departments.AddRange(
                new Department { HospitalId = hospitalId, DepartmentName = "General Medicine", Description = "Primary healthcare and general consultation." },
                new Department { HospitalId = hospitalId, DepartmentName = "Cardiology", Description = "Heart and cardiovascular care." },
                new Department { HospitalId = hospitalId, DepartmentName = "Orthopedics", Description = "Bones, joints, and mobility care." },
                new Department { HospitalId = hospitalId, DepartmentName = "Pediatrics", Description = "Healthcare for children." }
            );
            await _db.SaveChangesAsync();
        }

        var unassignedDepartments = await _db.Departments.Where(x => x.HospitalId == null).ToListAsync();
        if (unassignedDepartments.Count > 0)
        {
            var hospitalId = await _db.Hospitals.Select(x => x.HospitalId).FirstAsync();
            foreach (var department in unassignedDepartments)
                department.HospitalId = hospitalId;
            await _db.SaveChangesAsync();
        }
    }
}
