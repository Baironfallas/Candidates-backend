

using System.ComponentModel.DataAnnotations;

namespace Services.Dtos.user;

public class LoginUserDto
{
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
}
