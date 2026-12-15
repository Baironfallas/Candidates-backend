namespace Services.Dtos.Companies;

public class CompanyResponseDto
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
