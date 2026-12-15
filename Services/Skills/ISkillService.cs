using Services.Dtos.Skills;

namespace Services.Skills;

public interface ISkillService
{
    Task<IEnumerable<SkillDto>> GetAllAsync();
}
