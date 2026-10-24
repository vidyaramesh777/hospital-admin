using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Booking
{
    public int BookingId { get; set; }

    [Required, StringLength(120)]
    public string PatientName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string PatientPhone { get; set; } = string.Empty;

    [Required]
    public int DoctorId { get; set; }

    public Doctor? Doctor { get; set; }

    [Required]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime AppointmentDate { get; set; } = DateTime.Now.AddDays(1);

    [Required, StringLength(30)]
    public string Status { get; set; } = "Scheduled";

    [StringLength(500)]
    public string? Notes { get; set; }
}
