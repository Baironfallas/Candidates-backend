using Entities;
using Microsoft.EntityFrameworkCore;
using Services.Data;
using Services.Dtos.JobOffers;
using Services.Exceptions;

namespace Services.JobOffers;

public class JobOfferService : IJobOfferService
{
    private readonly AppDbContext _context;

    public JobOfferService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<JobOfferResponseDto>> GetAllAsync()
    {
        return await _context.JobOffers
            .Select(JobOfferResponseDto.Projection)
            .ToListAsync();
    }

    public async Task<JobOfferResponseDto> AddAsync(JobOfferCreateDto dto)
    {
        var company = await _context.Companies.FindAsync(dto.CompanyId)
            ?? throw new NotFoundException($"La empresa con ID '{dto.CompanyId}' no existe.");

        var exists = await _context.JobOffers
            .AnyAsync(j => j.CompanyId == dto.CompanyId && j.Position.ToLower() == dto.Position.ToLower());

        if (exists)
            throw new BusinessException($"Ya existe una oferta con el puesto '{dto.Position}' para esta empresa.");

        var skillIds = dto.SkillIds.Distinct().ToList();
        var skills = await _context.Skills
            .Where(s => skillIds.Contains(s.SkillId))
            .ToListAsync();

        var missing = skillIds.Except(skills.Select(s => s.SkillId)).ToList();
        if (missing.Count > 0)
            throw new NotFoundException($"Las habilidades con ID '{string.Join(", ", missing)}' no existen.");

        var offer = new JobOffer
        {
            CompanyId = company.CompanyId,
            Position = dto.Position,
            Description = dto.Description,
            JobOfferSkills = skills.Select(s => new JobOfferSkill { SkillId = s.SkillId }).ToList()
        };

        _context.JobOffers.Add(offer);
        await _context.SaveChangesAsync();

        return new JobOfferResponseDto
        {
            JobOfferId = offer.JobOfferId,
            Position = offer.Position,
            Description = offer.Description,
            CompanyName = company.Name,
            Skills = skills.Select(s => s.Name).ToList()
        };
    }
}
