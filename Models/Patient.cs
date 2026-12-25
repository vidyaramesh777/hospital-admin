using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Patient
{
    public int PatientId { get; set; }
    [Required, StringLength(100), Display(Name = "Patient name")]
    public string PatientName { get; set; } = string.Empty;
    [Required, StringLength(20)]
    public string Gender { get; set; } = string.Empty;
    [Required, DataType(DataType.Date), Display(Name = "Date of birth")]
    public DateTime Dob { get; set; } = DateTime.Today.AddYears(-25);
    [Required, StringLength(20), Phone]
    public string Phone { get; set; } = string.Empty;
    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Address { get; set; } = string.Empty;
    [Required, StringLength(10), Display(Name = "Blood group")]
    public string BloodGroup { get; set; } = string.Empty;
    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;
    [Required, StringLength(50)]
    public string Password { get; set; } = string.Empty;
}
