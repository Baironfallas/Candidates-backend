using System.ComponentModel.DataAnnotations;

namespace Services.Dtos.UserSkills;

public class UserSkillCreateDto
{
    [Range(1, int.MaxValue)]
    public int SkillId { get; set; }
}
