using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Company
{
    public int CompanyId { get; set; }

    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Website { get; set; } = string.Empty;

    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    public ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();
}
