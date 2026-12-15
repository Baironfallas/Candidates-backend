using Microsoft.EntityFrameworkCore;
using Services.Data;
using Services.Dtos.Skills;

namespace Services.Skills;

public class SkillService : ISkillService
{
    private readonly AppDbContext _context;

    public SkillService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SkillDto>> GetAllAsync()
    {
        return await _context.Skills
            .Select(s => new SkillDto
            {
                SkillId = s.SkillId,
                Name = s.Name
            })
            .ToListAsync();
    }
}
