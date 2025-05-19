using Services.Dtos.UserSkills;

namespace Services.UserSkills { 

 
    public interface IUserSkillService
    {
        Task<bool> AssociateSkillAsync(UserSkillCreateDto dto);
        Task<bool> RemoveSkillAsync(int candidateId, int skillId);

        Task<IEnumerable<UserSkillReadDto>> GetSkillsByUserAsync(int candidateId);

    }
}
