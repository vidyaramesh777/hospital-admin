using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Department
{
    public int DepartmentId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}
