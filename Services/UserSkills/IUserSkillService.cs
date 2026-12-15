using Services.Dtos.UserSkills;

namespace Services.UserSkills;

public interface IUserSkillService
{
    Task<IEnumerable<UserSkillReadDto>> GetSkillsByUserAsync(int userId);
    Task AddSkillAsync(int userId, int skillId);
    Task RemoveSkillAsync(int userId, int skillId);
}
