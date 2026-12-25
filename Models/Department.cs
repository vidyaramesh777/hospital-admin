using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Department
{
    public int DepartmentId { get; set; }
    [Display(Name = "Hospital")]
    public int? HospitalId { get; set; }
    public Hospital? Hospital { get; set; }
    [Required, StringLength(100), Display(Name = "Department name")]
    public string DepartmentName { get; set; } = string.Empty;
    [StringLength(1000)]
    public string? Description { get; set; }
}
