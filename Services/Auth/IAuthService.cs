using Services.Dtos.Users;

namespace Services.Auth;

public interface IAuthService
{
    Task<string> LoginAsync(LoginUserDto dto);
}
