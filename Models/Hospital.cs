using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Hospital
{
    public int HospitalId { get; set; }
    [Required, StringLength(100), Display(Name = "Hospital name")]
    public string HospitalName { get; set; } = string.Empty;
    [Required]
    public string Address { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string Place { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string District { get; set; } = string.Empty;
    [Required, StringLength(20), Phone]
    public string Phone { get; set; } = string.Empty;
    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;
    [Required, StringLength(255)]
    public string Password { get; set; } = string.Empty;
}
