using Microsoft.EntityFrameworkCore;
using HospitalManagement.Models;

namespace HospitalManagement.Data;

public class DatabaseSeeder
{
    private readonly HospitalDbContext _db;
    public DatabaseSeeder(HospitalDbContext db)
    {
        _db = db;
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
                Password = "Admin@123"
            });
            await _db.SaveChangesAsync();
        }

        if (!await _db.Departments.AnyAsync())
        {
            _db.Departments.AddRange(
                new Department { DepartmentName = "General Medicine", Description = "Primary healthcare and general consultation." },
                new Department { DepartmentName = "Cardiology", Description = "Heart and cardiovascular care." },
                new Department { DepartmentName = "Orthopedics", Description = "Bones, joints, and mobility care." },
                new Department { DepartmentName = "Pediatrics", Description = "Healthcare for children." }
            );
            await _db.SaveChangesAsync();
        }
    }
}
