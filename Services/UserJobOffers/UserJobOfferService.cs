using Entities;
using Microsoft.EntityFrameworkCore;
using Services.Data;
using Services.Dtos.JobOffers;
using Services.Exceptions;

namespace Services.UserJobOffers;

public class UserJobOfferService : IUserJobOfferService
{
    private readonly AppDbContext _context;

    public UserJobOfferService(AppDbContext context)
    {
        _context = context;
    }

    public async Task ApplyAsync(int userId, int jobOfferId)
    {
        if (!await _context.JobOffers.AnyAsync(j => j.JobOfferId == jobOfferId))
            throw new NotFoundException($"Oferta con ID {jobOfferId} no existe.");

        if (await _context.UserJobOffers.AnyAsync(x => x.UserId == userId && x.JobOfferId == jobOfferId))
            throw new BusinessException("Ya estás postulado a esta oferta.");

        _context.UserJobOffers.Add(new UserJobOffer { UserId = userId, JobOfferId = jobOfferId });
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<JobOfferResponseDto>> GetUserJobOffersAsync(int userId)
    {
        return await _context.UserJobOffers
            .Where(x => x.UserId == userId)
            .Select(x => x.JobOffer!)
            .Select(JobOfferResponseDto.Projection)
            .ToListAsync();
    }

    public async Task DeleteApplicationAsync(int userId, int jobOfferId)
    {
        var application = await _context.UserJobOffers
            .FirstOrDefaultAsync(x => x.UserId == userId && x.JobOfferId == jobOfferId)
            ?? throw new NotFoundException("No se encontró la postulación.");

        _context.UserJobOffers.Remove(application);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<JobOfferResponseDto>> GetOffersMatchingUserSkillsAsync(int userId)
    {
        return await _context.JobOffers
            .Where(j => j.JobOfferSkills.Any(js =>
                _context.UserSkills.Any(us => us.UserId == userId && us.SkillId == js.SkillId)))
            .Select(JobOfferResponseDto.Projection)
            .ToListAsync();
    }
}
