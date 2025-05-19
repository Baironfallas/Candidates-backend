using Services.Dtos.jobOffer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.UserJobOffers
{
    public interface ISvUserJobOffer
    {
        Task PostulateAsync(int userId, int jobOfferId);
        Task<IEnumerable<JobOfferResponseDto>> GetUserJobOffersAsync(int userId);
        Task DeletePostulationAsync(int userId, int jobOfferId);

        Task<IEnumerable<JobOfferResponseDto>> GetOffersMatchingUserSkillsAsync(int userId);
    }
}
