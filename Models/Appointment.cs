using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Appointment
{
    public int AppointmentId { get; set; }
    [Required, Display(Name = "Hospital")]
    public int HospitalId { get; set; }
    public Hospital? Hospital { get; set; }
    [Required, Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    [Required, Display(Name = "Department")]
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
    [Required, Display(Name = "Doctor")]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    [Required, DataType(DataType.Date), Display(Name = "Appointment date")]
    public DateTime AppointmentDate { get; set; } = DateTime.Today;
    [Required, StringLength(20), Display(Name = "Appointment time")]
    public string AppointmentTime { get; set; } = string.Empty;
    [DataType(DataType.DateTime), Display(Name = "Booking date")]
    public DateTime BookingDate { get; set; } = DateTime.Now;
    [Required, StringLength(30)]
    public string Status { get; set; } = "Scheduled";
}
