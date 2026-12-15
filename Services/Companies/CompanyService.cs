using Entities;
using Microsoft.EntityFrameworkCore;
using Services.Data;
using Services.Dtos.Companies;
using Services.Exceptions;

namespace Services.Companies;

public class CompanyService : ICompanyService
{
    private readonly AppDbContext _context;

    public CompanyService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CompanyResponseDto>> GetAllAsync()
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

    public async Task<CompanyResponseDto> AddAsync(CreateCompanyDto dto)
    {
        var exists = await _context.Companies
            .AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower());

        if (exists)
            throw new BusinessException($"Ya existe una empresa con el nombre '{dto.Name}'.");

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
}
