namespace HospitalManagement.Models;

public class HospitalAdmin
{
    public int HospitalAdminId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
