using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.ViewModels;

public class PatientRegistrationViewModel
{
    [Required, StringLength(100)]
    public string PatientName { get; set; } = string.Empty;
    [Required, StringLength(20)]
    public string Gender { get; set; } = string.Empty;
    [Required, DataType(DataType.Date)]
    public DateTime Dob { get; set; } = DateTime.Today.AddYears(-25);
    [Required, StringLength(20), Phone]
    public string Phone { get; set; } = string.Empty;
    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Address { get; set; } = string.Empty;
    [Required, StringLength(10)]
    public string BloodGroup { get; set; } = string.Empty;
    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
