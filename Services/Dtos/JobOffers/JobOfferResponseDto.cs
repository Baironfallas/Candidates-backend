using System.Linq.Expressions;
using Entities;

namespace Services.Dtos.JobOffers;

public class JobOfferResponseDto
{
    public int JobOfferId { get; set; }
    public string Position { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();

    // Shared EF projection so every query maps offers the same way (translated to SQL).
    public static readonly Expression<Func<JobOffer, JobOfferResponseDto>> Projection = j => new JobOfferResponseDto
    {
        JobOfferId = j.JobOfferId,
        Position = j.Position,
        Description = j.Description,
        CompanyName = j.Company!.Name,
        Skills = j.JobOfferSkills.Select(js => js.Skill!.Name).ToList()
    };
}
