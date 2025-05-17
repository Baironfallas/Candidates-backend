
using Services.Dtos.user;

namespace Services.Auth;

public interface IAuthService
{
    Task<string> LoginAsync(LoginUserDto loginUserDto); 
}
