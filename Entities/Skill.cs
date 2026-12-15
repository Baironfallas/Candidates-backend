using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Skill
{
    public int SkillId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    public ICollection<JobOfferSkill> JobOfferSkills { get; set; } = new List<JobOfferSkill>();
}
