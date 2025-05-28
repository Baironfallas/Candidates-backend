using Microsoft.EntityFrameworkCore;
using Services.Auth;
using Services.Dtos.user;
using Services.MyDbContext;

public class AuthService : IAuthService
{
    private readonly MyContext _context;
    private readonly JwtTokenGenerator _tokenGenerator;

    public AuthService(MyContext context, JwtTokenGenerator tokenGenerator)
    {
        _context = context;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<string> LoginAsync(LoginUserDto dto)
    {
        var user = await _context.Users
            .Include(u => u.Role) 
            .FirstOrDefaultAsync(u =>
                u.Email.ToLower() == dto.Email.ToLower() &&
                u.Password == dto.Password); 

        if (user == null)
            throw new Exception("Credenciales inválidas");

        return _tokenGenerator.GenerateToken(user);
    }
}
