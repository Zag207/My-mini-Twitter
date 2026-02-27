using Application.Common.Interfaces;

namespace Application;

public class TestPasswordService : IPasswordService
{
    public string HashPassword(string password)
    {
        return password;
    }

    public bool VerifyHashedPassword(string hashedPassword, string providedPassword)
    {
        return hashedPassword == providedPassword;
    }
}