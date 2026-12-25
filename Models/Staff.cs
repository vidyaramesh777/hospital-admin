using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Staff
{
    public int StaffId { get; set; }

    [Required, Display(Name = "Hospital")]
    public int HospitalId { get; set; }
    public Hospital? Hospital { get; set; }

    [Required, StringLength(100), Display(Name = "Staff name")]
    public string StaffName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Job title")]
    public string Role { get; set; } = string.Empty;

    [Required, StringLength(20), Phone]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string Password { get; set; } = string.Empty;
}
