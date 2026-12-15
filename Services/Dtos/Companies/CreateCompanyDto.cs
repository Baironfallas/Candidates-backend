using System.ComponentModel.DataAnnotations;

namespace Services.Dtos.Companies;

public class CreateCompanyDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, Url, MaxLength(300)]
    public string Website { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;
}
