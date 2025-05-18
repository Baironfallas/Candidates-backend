    using Microsoft.EntityFrameworkCore;
    using Services.MyDbContext;
    using Entities;
    using Microsoft.Extensions.Logging;
    using Services.Exceptions;
    using Services.Dtos.jobOffer;



namespace Services.Offers
    {
        public class SvJobOffer: ISvJobOffer
        {
            private readonly  MyContext _context;
            private readonly ILogger<SvJobOffer> _logger;

            public SvJobOffer(MyContext context, ILogger<SvJobOffer> logger)
            {
                _context = context;
                _logger = logger;
            }

            public async Task<IEnumerable<JobOfferResponseDto>> GetAllAsync()
            {
                try
                {
                    return await _context.JobOffers
                        .Include(j => j.Companies)
                        .Select(j => new JobOfferResponseDto
                     {
                            JobOfferId = j.JobOfferId,
                            Position = j.Position,
                            Description = j.Description,
                            CompanyName = j.Companies.Name
                    })
                            .ToListAsync();
                }
                catch (Exception ex)
                {
                
                    _logger.LogError(ex,"Error al obtener las consultas.");
                    throw;
                }
            }
       

            public async Task<JobOfferResponseDto> AddAsync(JobOfferCreateDto dto)
            {
                try
                {
                     var exists= await _context.JobOffers
                        .AnyAsync(j => j.Position.ToLower() == dto.Position.ToLower() && j.CompanyId == dto.CompanyId);


                        if(exists)
                        {
                            throw new BusinessException($"Ya existe una oferta con el puesto '{dto.Position}' para esta empresa.");
                        }

                        var companyExists = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyId == dto.CompanyId);

                        if (companyExists == null)
                        {
                               throw new BusinessException($"La empresa con ID '{dto.CompanyId}' no existe.");
                        }

                        var offer = new JobOffer
                        {
                            CompanyId = dto.CompanyId,
                            Position = dto.Position,
                            Description = dto.Description,
                        };

                    _context.JobOffers.Add(offer);
                    await _context.SaveChangesAsync();

                    var company = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyId == offer.CompanyId);

                    return new JobOfferResponseDto
                    {
                        JobOfferId = offer.JobOfferId,
                        Position = offer.Position,
                        Description = offer.Description,
                        CompanyName = company?.Name ?? "Desconocida"
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al agregar la oferta de trabajo.");
                    throw;
                }
            }    
        }
}
