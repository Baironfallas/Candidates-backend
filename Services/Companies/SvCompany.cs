using Microsoft.EntityFrameworkCore;
using Services.MyDbContext;
using Entities;
using Microsoft.Extensions.Logging;
using Services.Exceptions;
using Services.Dtos.company;


namespace Services.Companies
{
    public class SvCompany : ISvCompany
    {
        private readonly MyContext _context;
        private readonly ILogger<SvCompany> _logger;

        public SvCompany(MyContext context, ILogger<SvCompany> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<CompanyResponseDto>> GetAllAsync()
        {
            try
            {
                return await _context.Companies
                    .Select(c => new CompanyResponseDto
                    {
                        CompanyId = c.CompanyId,
                        Name = c.Name,
                        Website = c.Website,
                        Email = c.Email
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las empresas.");
                throw;
            }
        }

        public async Task<CompanyResponseDto> AddAsync(CreateCompanyDto dto)
        {
            try
            {
                var exists = await _context.Companies
                    .AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower());


                if (exists)
                {
                    throw new BusinessException($"Ya existe una empresa con el nombre '{dto.Name}.");
                }
                var company = new Company
                {
                    Name = dto.Name,
                    Website = dto.Website,
                    Email = dto.Email
                };

                 _context.Companies.Add(company);

                await _context.SaveChangesAsync();

                return new CompanyResponseDto
                {
                    CompanyId = company.CompanyId,
                    Name = company.Name,
                    Website = company.Website,
                    Email = company.Email
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar la empresa.");
                throw;
            }
        }
    }
}
