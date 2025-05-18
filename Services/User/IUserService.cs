using Services.Dtos.user;
namespace Services.Candidate;

public interface IUserService
{
    Task<IEnumerable<UserResponseDto>> GetAllAsync();

    Task<UserResponseDto> CreateAsync(CreateUserDto dto);

    Task DeleteAsync(int UserId);
}
