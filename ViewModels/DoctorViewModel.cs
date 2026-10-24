using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalManagement.ViewModels;

public class DoctorViewModel
{
    public int DoctorId { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Doctor name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    [Required, StringLength(120)]
    public string Qualification { get; set; } = string.Empty;

    [Range(0, 60)]
    [Display(Name = "Experience in years")]
    public int ExperienceYears { get; set; }

    [Range(0, 1000000)]
    [Display(Name = "Consultation fee")]
    public decimal ConsultationFee { get; set; }

    [Display(Name = "Available for appointments")]
    public bool IsAvailable { get; set; } = true;

    [Phone]
    public string? Phone { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    public IEnumerable<SelectListItem> Departments { get; set; } = [];
}
