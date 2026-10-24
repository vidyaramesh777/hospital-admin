using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Staff
{
    public int StaffId { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Role { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(120), EmailAddress]
    public string? Email { get; set; }

    [DataType(DataType.Date)]
    public DateTime JoiningDate { get; set; } = DateTime.Today;

    public bool IsActive { get; set; } = true;
}
