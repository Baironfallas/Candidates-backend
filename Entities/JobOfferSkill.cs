namespace Entities;

public class JobOfferSkill
{
    public int JobOfferId { get; set; }
    public JobOffer? JobOffer { get; set; }

    public int SkillId { get; set; }
    public Skill? Skill { get; set; }
}
