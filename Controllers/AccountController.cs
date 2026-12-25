using HospitalManagement.Data;
using HospitalManagement.Models;
using HospitalManagement.Services;
using HospitalManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers;

public class AccountController : Controller
{
    private readonly HospitalDbContext _db;
    private readonly IPasswordService _passwords;

    public AccountController(HospitalDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("Role") is not null)
            return RedirectToRoleHome();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var hospital = await _db.Hospitals
            .FirstOrDefaultAsync(x => x.Username == model.Username.Trim());

        if (hospital is null || !_passwords.VerifyPassword(model.Password, hospital.Password))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        if (!_passwords.IsHashed(hospital.Password))
        {
            hospital.Password = _passwords.HashPassword(model.Password);
            await _db.SaveChangesAsync();
        }

        SetSession("Admin", hospital.HospitalId, hospital.Username, hospital.HospitalName);
        HttpContext.Session.SetString("AdminUsername", hospital.Username);
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult DoctorLogin() => View("DoctorLogin");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DoctorLogin(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var doctor = await _db.Doctors.FirstOrDefaultAsync(x => x.Username == model.Username.Trim());
        if (doctor is null || !_passwords.VerifyPassword(model.Password, doctor.Password))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        if (!_passwords.IsHashed(doctor.Password))
        {
            doctor.Password = _passwords.HashPassword(model.Password);
            await _db.SaveChangesAsync();
        }

        SetSession("Doctor", doctor.DoctorId, doctor.Username, doctor.DoctorName);
        return RedirectToAction("Index", "DoctorPortal");
    }

    [HttpGet]
    public IActionResult PatientLogin() => View("PatientLogin");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PatientLogin(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var patient = await _db.Patients.FirstOrDefaultAsync(x => x.Username == model.Username.Trim());
        if (patient is null || !_passwords.VerifyPassword(model.Password, patient.Password))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        if (!_passwords.IsHashed(patient.Password))
        {
            patient.Password = _passwords.HashPassword(model.Password);
            await _db.SaveChangesAsync();
        }

        SetSession("Patient", patient.PatientId, patient.Username, patient.PatientName);
        return RedirectToAction("Appointments", "PatientPortal");
    }

    [HttpGet]
    public IActionResult Register() => View(new PatientRegistrationViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(PatientRegistrationViewModel model)
    {
        if (await _db.Patients.AnyAsync(x => x.Username == model.Username.Trim()))
            ModelState.AddModelError(nameof(model.Username), "That username is already registered.");
        if (await _db.Patients.AnyAsync(x => x.Phone == model.Phone.Trim()))
            ModelState.AddModelError(nameof(model.Phone), "That phone number is already registered.");
        if (model.Dob.Date >= DateTime.Today)
            ModelState.AddModelError(nameof(model.Dob), "Date of birth must be in the past.");

        if (!ModelState.IsValid)
            return View(model);

        var patient = new Patient
        {
            PatientName = model.PatientName.Trim(),
            Gender = model.Gender,
            Dob = model.Dob.Date,
            Phone = model.Phone.Trim(),
            Email = model.Email.Trim(),
            Address = model.Address.Trim(),
            BloodGroup = model.BloodGroup.Trim(),
            Username = model.Username.Trim(),
            Password = _passwords.HashPassword(model.Password)
        };
        _db.Patients.Add(patient);
        await _db.SaveChangesAsync();

        SetSession("Patient", patient.PatientId, patient.Username, patient.PatientName);
        return RedirectToAction("Appointments", "PatientPortal");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    private void SetSession(string role, int userId, string username, string name)
    {
        HttpContext.Session.SetString("Role", role);
        HttpContext.Session.SetInt32("UserId", userId);
        HttpContext.Session.SetString("Username", username);
        HttpContext.Session.SetString("DisplayName", name);
    }

    private IActionResult RedirectToRoleHome() =>
        HttpContext.Session.GetString("Role") switch
        {
            "Admin" => RedirectToAction("Index", "Dashboard"),
            "Doctor" => RedirectToAction("Index", "DoctorPortal"),
            "Patient" => RedirectToAction("Appointments", "PatientPortal"),
            _ => RedirectToAction(nameof(Login))
        };
}
