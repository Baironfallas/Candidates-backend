using System.ComponentModel.DataAnnotations;

namespace Entities;

public class JobOffer
{
    public int JobOfferId { get; set; }

    [MaxLength(200)]
    public string Position { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    public ICollection<JobOfferSkill> JobOfferSkills { get; set; } = new List<JobOfferSkill>();
    public ICollection<UserJobOffer> UserJobOffers { get; set; } = new List<UserJobOffer>();
}
