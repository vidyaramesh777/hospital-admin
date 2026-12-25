namespace HospitalManagement.Services;

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string storedHash);
    bool IsHashed(string value);
}
