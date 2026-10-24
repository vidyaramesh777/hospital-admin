using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models;

public class Doctor
{
    public int DoctorId { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    [Required, StringLength(120)]
    public string Qualification { get; set; } = string.Empty;

    [Range(0, 60)]
    public int ExperienceYears { get; set; }

    [Range(0, 1000000)]
    public decimal ConsultationFee { get; set; }

    public bool IsAvailable { get; set; } = true;

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(120), EmailAddress]
    public string? Email { get; set; }
}
