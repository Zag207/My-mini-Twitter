namespace Application.Common.Interfaces;

public interface IPasswordService
{
    public string HashPassword(string password);
    public bool VerifyHashedPassword(string hashedPassword, string providedPassword);
}