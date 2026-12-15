using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Data;
using Services.Dtos.Users;
using Services.Exceptions;

namespace Services.Users;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(AppDbContext context, IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        return await _context.Users
            .Select(u => new UserResponseDto
            {
                UserId = u.UserId,
                Name = u.Name,
                Surname = u.Surname,
                Email = u.Email,
                RoleName = u.Role!.Name
            })
            .ToListAsync();
    }

    public async Task<UserResponseDto> GetByIdAsync(int userId)
    {
        return await _context.Users
            .Where(u => u.UserId == userId)
            .Select(u => new UserResponseDto
            {
                UserId = u.UserId,
                Name = u.Name,
                Surname = u.Surname,
                Email = u.Email,
                RoleName = u.Role!.Name
            })
            .FirstOrDefaultAsync()
            ?? throw new NotFoundException($"No se encontró el usuario con ID {userId}.");
    }

    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _context.Users.AnyAsync(u => u.Email == email))
            throw new BusinessException("Ya existe un usuario con ese email.");

        var user = new User
        {
            Name = dto.Name,
            Surname = dto.Surname,
            Email = email,
            RoleId = Role.CandidateId
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(user.UserId);
    }

    public async Task DeleteAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new NotFoundException($"No se encontró el usuario con ID {userId}.");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }
}
