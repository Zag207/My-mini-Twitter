using Application.Common.DTO;

namespace Application.Common.Interfaces;

public interface IAuthService
{
    public Task<Result<RegisterUserDto>> RegisterUser(CreateUserDto newUser, CancellationToken ct);
    public Task<Result<string>> Login(string username, string password,  CancellationToken ct);
}