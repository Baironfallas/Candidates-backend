using Services.Dtos.JobOffers;

namespace Services.UserJobOffers;

public interface IUserJobOfferService
{
    Task ApplyAsync(int userId, int jobOfferId);
    Task<IEnumerable<JobOfferResponseDto>> GetUserJobOffersAsync(int userId);
    Task DeleteApplicationAsync(int userId, int jobOfferId);
    Task<IEnumerable<JobOfferResponseDto>> GetOffersMatchingUserSkillsAsync(int userId);
}
