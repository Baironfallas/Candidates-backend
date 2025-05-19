using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Services.Dtos.UserSkills;
using Services.MyDbContext;
using Entities;

namespace Services.UserSkills
{
    public class UserSkillService : IUserSkillService
    {
        private readonly MyContext _context;
        public UserSkillService(MyContext context) => _context = context;

        public async Task<bool> AssociateSkillAsync(UserSkillCreateDto dto)
        {
            try
            {
                if (!await _context.Users.AnyAsync(u => u.UserId == dto.CandidateId))
                    return false;

                if (!await _context.Habilities.AnyAsync(h => h.HabilityId == dto.SkillId))
                    return false;

                if (await _context.UserHabilities
                    .AnyAsync(uh => uh.UserId == dto.CandidateId && uh.HabilityId == dto.SkillId))
                    return true;

                var link = new UserHability
                {
                    UserId = dto.CandidateId,
                    HabilityId = dto.SkillId
                };
                await _context.Set<UserHability>().AddAsync(link);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al asociar la habilidad", ex);
            }
        }

        public async Task<bool> RemoveSkillAsync(int candidateId, int skillId)
        {
            var link = await _context.UserHabilities
                .FirstOrDefaultAsync(uh => uh.UserId == candidateId && uh.HabilityId == skillId);

            if (link == null)
                return false;

            _context.UserHabilities.Remove(link);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserSkillReadDto>> GetSkillsByUserAsync(int candidateId)
        {
            // Si el usuario no existe, devolvemos lista vacía
            if (!await _context.Users.AnyAsync(u => u.UserId == candidateId))
                return Enumerable.Empty<UserSkillReadDto>();

            return await _context.UserHabilities
                .Where(uh => uh.UserId == candidateId)
                .Include(uh => uh.Hability)
                .Select(uh => new UserSkillReadDto
                {
                    SkillId = uh.HabilityId,
                    Name = uh.Hability.Name
                })
                .ToListAsync();
        }
    }
}
