using Services.Dtos.Users;

namespace Services.Users;

public interface IUserService
{
    Task<IEnumerable<UserResponseDto>> GetAllAsync();
    Task<UserResponseDto> GetByIdAsync(int userId);
    Task<UserResponseDto> CreateAsync(CreateUserDto dto);
    Task DeleteAsync(int userId);
}
