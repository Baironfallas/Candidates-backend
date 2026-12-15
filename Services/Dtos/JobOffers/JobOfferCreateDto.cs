using System.ComponentModel.DataAnnotations;

namespace Services.Dtos.JobOffers;

public class JobOfferCreateDto
{
    [Range(1, int.MaxValue)]
    public int CompanyId { get; set; }

    [Required, MaxLength(200)]
    public string Position { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public List<int> SkillIds { get; set; } = new();
}
