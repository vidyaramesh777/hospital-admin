using HospitalManagement.Models;
using HospitalManagement.Services;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Data;

public class DatabaseSeeder
{
    private readonly HospitalDbContext _db;
    private readonly IPasswordService _passwordService;

    public DatabaseSeeder(HospitalDbContext db, IPasswordService passwordService)
    {
        _db = db;
        _passwordService = passwordService;
    }

    public async Task SeedAsync()
    {
        await _db.Database.EnsureCreatedAsync();

        if (!await _db.Departments.AnyAsync())
        {
            _db.Departments.AddRange(
                new Department { Name = "General Medicine", Description = "Primary healthcare and general consultation." },
                new Department { Name = "Cardiology", Description = "Heart and cardiovascular care." },
                new Department { Name = "Orthopedics", Description = "Bones, joints, and mobility care." },
                new Department { Name = "Pediatrics", Description = "Healthcare for children." }
            );

            await _db.SaveChangesAsync();
        }

        if (!await _db.HospitalAdmins.AnyAsync())
        {
            var admin = new HospitalAdmin
            {
                Username = "admin",
                FullName = "Hospital Administrator",
                PasswordHash = _passwordService.HashPassword("Admin@123")
            };

            _db.HospitalAdmins.Add(admin);
            await _db.SaveChangesAsync();
        }
    }
}
