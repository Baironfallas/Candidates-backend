using Entities;
using Microsoft.EntityFrameworkCore;
using Services.Data;
using Services.Dtos.UserSkills;
using Services.Exceptions;

namespace Services.UserSkills;

public class UserSkillService : IUserSkillService
{
    private readonly AppDbContext _context;

    public UserSkillService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserSkillReadDto>> GetSkillsByUserAsync(int userId)
    {
        return await _context.UserSkills
            .Where(us => us.UserId == userId)
            .Select(us => new UserSkillReadDto
            {
                SkillId = us.SkillId,
                Name = us.Skill!.Name
            })
            .ToListAsync();
    }

    public async Task AddSkillAsync(int userId, int skillId)
    {
        if (!await _context.Skills.AnyAsync(s => s.SkillId == skillId))
            throw new NotFoundException($"La habilidad con ID {skillId} no existe.");

        // Idempotent: adding a skill the user already has is not an error.
        if (await _context.UserSkills.AnyAsync(us => us.UserId == userId && us.SkillId == skillId))
            return;

        _context.UserSkills.Add(new UserSkill { UserId = userId, SkillId = skillId });
        await _context.SaveChangesAsync();
    }

    public async Task RemoveSkillAsync(int userId, int skillId)
    {
        var link = await _context.UserSkills
            .FirstOrDefaultAsync(us => us.UserId == userId && us.SkillId == skillId)
            ?? throw new NotFoundException("La asociación no existe.");

        _context.UserSkills.Remove(link);
        await _context.SaveChangesAsync();
    }
}
