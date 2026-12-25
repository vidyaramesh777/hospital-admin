using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Doctor
{
    public int DoctorId { get; set; }

    [Required]
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Doctor name")]
    public string DoctorName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Gender { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Qualification { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [Range(0, 80)]
    public int Experience { get; set; }

    [Required, StringLength(10)]
    [Display(Name = "Consultation fee")]
    public string ConsultationFee { get; set; } = string.Empty;

    [Required, StringLength(20), Phone]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Available details")]
    public string? AvailableDetails { get; set; }

    [StringLength(100)]
    [Display(Name = "Available time")]
    public string? AvailableTime { get; set; }

    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Password { get; set; } = string.Empty;
}
