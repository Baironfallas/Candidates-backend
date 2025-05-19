using Entities;
using Microsoft.Extensions.Logging;
using Services.Dtos.jobOffer;
using Services.Exceptions;
using Services.MyDbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.UserJobOffers
{
    public class UserJobOfferService : ISvUserJobOffer
    {
        private readonly MyContext _context;
        private readonly ILogger<UserJobOfferService> _logger;
        public UserJobOfferService(MyContext context , ILogger<UserJobOfferService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task PostulateAsync(int userId, int jobOfferId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId)
                    ?? throw new BusinessException($"Usuario con ID {userId} no existe.");

                var offer = await _context.JobOffers.FindAsync(jobOfferId)
                    ?? throw new BusinessException($"Oferta con ID {jobOfferId} no existe.");

                
                var exists = await _context.UserJobOffers.AnyAsync(x =>
                    x.UserId == userId && x.JobOfferId == jobOfferId);

                if (exists)
                    throw new BusinessException("Ya estás postulado a esta oferta.");

                
                _context.UserJobOffers.Add(new UserJobOffer
                {
                    UserId = userId,
                    JobOfferId = jobOfferId
                });

                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al postularse a la oferta.");
                throw;
            }   
        }
        public async Task<IEnumerable<JobOfferResponseDto>> GetOffersMatchingUserSkillsAsync(int userId)
        {
            try
            {
                var userSkillIds = await _context.UserHabilities
                    .Where(uh => uh.UserId == userId)
                    .Select(uh => uh.HabilityId)
                    .ToListAsync();

                if (!userSkillIds.Any())
                    return Enumerable.Empty<JobOfferResponseDto>();

                var offers = await _context.JobOffers
                    .Include(jo => jo.Companies)
                    .Include(jo => jo.JobOfferHabilities)
                        .ThenInclude(jh => jh.Hability)
                    .Where(jo =>
                        jo.JobOfferHabilities.Any(jh => userSkillIds.Contains(jh.HabilityId))) // ✅ solo filtra las ofertas
                    .ToListAsync();

                return offers.Select(jo => new JobOfferResponseDto
                {
                    JobOfferId = jo.JobOfferId,
                    Position = jo.Position,
                    Description = jo.Description,
                    CompanyName = jo.Companies!.Name,
                    abilities = jo.JobOfferHabilities
                        .Select(jh => jh.Hability!.Name) // ✅ sin filtro, se muestran todas
                        .ToList()
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener ofertas con habilidades coincidentes del usuario.");
                throw;
            }
        }


        public async Task<IEnumerable<JobOfferResponseDto>> GetUserJobOffersAsync(int userId)
        {
            try
            {
                return await _context.UserJobOffers
                    .Where(ujo => ujo.UserId == userId)
                    .Include(ujo => ujo.JobOffer)
                        .ThenInclude(j => j.Companies)
                    .Include(ujo => ujo.JobOffer)
                        .ThenInclude(j => j.JobOfferHabilities)
                        .ThenInclude(jh => jh.Hability)
                    .Select(ujo => new JobOfferResponseDto
                    {
                        JobOfferId = ujo.JobOffer!.JobOfferId,
                        Position = ujo.JobOffer.Position,
                        Description = ujo.JobOffer.Description,
                        CompanyName = ujo.JobOffer.Companies!.Name,
                        abilities = ujo.JobOffer.JobOfferHabilities
                        .Select(jh => jh.Hability!.Name)
                        .ToList()
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las postulaciones del usuario.");
                throw;
            }
        }

        public async Task DeletePostulationAsync(int userId, int jobOfferId)
        {
            try { 
            var post = await _context.UserJobOffers.FirstOrDefaultAsync(x =>
                x.UserId == userId && x.JobOfferId == jobOfferId);

            if (post == null)
                throw new NotFoundException("No se encontró la postulación.");

            _context.UserJobOffers.Remove(post);
            await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar la postulación.");
                throw;
            }
        }
    }

}
