using Application.Common.Interfaces;

namespace Application;

public class BCryptPasswordService : IPasswordService
{
    public string HashPassword(string password) 
        => BCrypt.Net.BCrypt.HashPassword(password);

    public bool VerifyHashedPassword(string hashedPassword, string providedPassword)
        => BCrypt.Net.BCrypt.Verify(providedPassword, hashedPassword);
}