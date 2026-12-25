using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.ViewModels;

public class AppointmentBookingViewModel
{
    [Required, Display(Name = "Hospital")]
    public int HospitalId { get; set; }
    [Required, Display(Name = "Department")]
    public int DepartmentId { get; set; }
    [Required, Display(Name = "Doctor")]
    public int DoctorId { get; set; }
    [Required, DataType(DataType.Date), Display(Name = "Appointment date")]
    public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1);
    [Required, StringLength(20), Display(Name = "Appointment time")]
    public string AppointmentTime { get; set; } = string.Empty;
}
