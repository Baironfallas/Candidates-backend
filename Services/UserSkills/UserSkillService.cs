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
                throw new Exception("Eror al asociar la habildad", ex);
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
    }
}
