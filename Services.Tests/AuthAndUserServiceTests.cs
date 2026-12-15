using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Services.Auth;
using Services.Dtos.Users;
using Services.Exceptions;
using Services.Users;

namespace Services.Tests;

public class AuthAndUserServiceTests : IDisposable
{
    private readonly TestDb _db = new();
    private readonly PasswordHasher<User> _hasher = new();
    private readonly UserService _users;
    private readonly AuthService _auth;

    public AuthAndUserServiceTests()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = new string('k', 48),
                ["Jwt:Issuer"] = "test",
                ["Jwt:Audience"] = "test"
            })
            .Build();

        _users = new UserService(_db.Context, _hasher);
        _auth = new AuthService(_db.Context, new JwtTokenGenerator(config), _hasher);
    }

    public void Dispose() => _db.Dispose();

    private static CreateUserDto NewUser(string email = "ana@example.com") => new()
    {
        Name = "Ana",
        Surname = "Pérez",
        Email = email,
        Password = "Password123"
    };

    [Fact]
    public async Task Create_StoresHashedPasswordAndNormalizedEmail()
    {
        var created = await _users.CreateAsync(NewUser(" Ana@Example.com "));

        var stored = _db.Context.Users.Single();
        Assert.Equal("ana@example.com", created.Email);
        Assert.Equal("Candidates", created.RoleName);
        Assert.NotEqual("Password123", stored.PasswordHash);
    }

    [Fact]
    public async Task Create_WithDuplicateEmail_Throws()
    {
        await _users.CreateAsync(NewUser());

        await Assert.ThrowsAsync<BusinessException>(() => _users.CreateAsync(NewUser("ANA@example.com")));
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        await _users.CreateAsync(NewUser());

        var token = await _auth.LoginAsync(new LoginUserDto { Email = "ANA@example.com", Password = "Password123" });

        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Theory]
    [InlineData("ana@example.com", "wrong-password")]
    [InlineData("nobody@example.com", "Password123")]
    public async Task Login_WithInvalidCredentials_Throws(string email, string password)
    {
        await _users.CreateAsync(NewUser());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _auth.LoginAsync(new LoginUserDto { Email = email, Password = password }));
    }

    [Fact]
    public async Task Delete_NonExistingUser_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _users.DeleteAsync(999));
    }
}
