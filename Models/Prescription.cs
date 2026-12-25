using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Prescription
{
    public int PrescriptionId { get; set; }
    [Required, Display(Name = "Appointment")]
    public int AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }
    [Required, Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    [Required, Display(Name = "Doctor")]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    [Required]
    public string Diagnosis { get; set; } = string.Empty;
    [Required]
    public string Medicines { get; set; } = string.Empty;
    [Required]
    public string Dosage { get; set; } = string.Empty;
    [StringLength(1000), Display(Name = "Laboratory tests")]
    public string? LaboratoryTests { get; set; }
    [Display(Name = "Recommendations")]
    public string? Recommendations { get; set; }
    [DataType(DataType.DateTime), Display(Name = "Prescription date")]
    public DateTime PrescriptionDate { get; set; } = DateTime.Now;
}
