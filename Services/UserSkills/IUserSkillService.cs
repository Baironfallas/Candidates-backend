using Services.Dtos.UserSkills;

namespace Services.UserSkills { 

    /// Servicio para asociar / desasociar habilidades de un candidato
    public interface IUserSkillService
    {
        Task<bool> AssociateSkillAsync(UserSkillCreateDto dto);
        Task<bool> RemoveSkillAsync(int candidateId, int skillId);
    }
}
