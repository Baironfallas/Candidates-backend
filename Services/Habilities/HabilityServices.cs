using Microsoft.EntityFrameworkCore;
using Services.Dtos.Hability;
using Services.MyDbContext;


namespace Services.Habilities
{
    public class HabilityService : IHabilityService
    {
        private readonly MyContext _context;
        public HabilityService(MyContext context) => _context = context;

        public async Task<IEnumerable<HabilityDto>> GetAllAsync()
        {
            return await _context.Habilities
                .Select(h => new HabilityDto
                {
                    HabilityId = h.HabilityId,
                    Name = h.Name
                })
                .ToListAsync();
        }
    }
}
