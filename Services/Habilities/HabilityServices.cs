using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Dtos.Hability;
using Services.MyDbContext;


namespace Services.Habilities
{
    public class HabilityService : IHabilityService
    {
        private readonly MyContext _context;
        private readonly ILogger<HabilityService> _logger;
        public HabilityService(MyContext context, ILogger<HabilityService> logger) { 
            
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<HabilityDto>> GetAllAsync()
        {
            try
            {
                return await _context.Habilities
                .Select(h => new HabilityDto
                {
                    HabilityId = h.HabilityId,
                    Name = h.Name
                })
                .ToListAsync();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtner habilidades");
                throw;

            }

        }
    }
}
