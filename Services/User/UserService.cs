using Entities;
using Microsoft.EntityFrameworkCore;
using Services.Candidate;
using Services.Dtos.user;
using Services.Exceptions;
using Services.MyDbContext;

namespace Services;

public class UserService : IUserService
{
    private readonly MyContext _context;

    public UserService(MyContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        return await _context.Users
            .Include(c => c.Role)
            .Select(c => new UserResponseDto
            {
                UserId = c.UserId,
                Name = c.Name,
                Surname = c.Surname,
                Email = c.Email,
                RoleName = c.Role.Name
            })
            .ToListAsync();
    }


    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
    {
        var candidate = new User
        {
            Name = dto.Name,
            Surname = dto.Surname,
            Email = dto.Email,
            Password = dto.Password,
            RoleId = 1 // Rol "Candidates"
        };

        _context.Users.Add(candidate);
        await _context.SaveChangesAsync();

        // Cargar el Role con Include
        var saved = await _context.Users
            .Include(c => c.Role)
            .FirstOrDefaultAsync(c => c.UserId == candidate.UserId);

        return new UserResponseDto
        {
            UserId = saved.UserId,
            Name = saved.Name,
            Surname = saved.Surname,
            Email = saved.Email,
            RoleName = saved.Role?.Name
        };
    }
    public async Task DeleteAsync(int UserId)
    {
        try
        {
            var userDelete = await _context.Users.FindAsync(UserId);

            if (userDelete == null)
            {
                throw new NotFoundException($"No se encontró el usuario con ID {UserId} para eliminar.");
            }

            _context.Users.Remove(userDelete);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al eliminar el usuario con ID {UserId}: {ex.Message}");
        }
    }

}
