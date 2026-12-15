using Services.Dtos.JobOffers;

namespace Services.JobOffers;

public interface IJobOfferService
{
    Task<IEnumerable<JobOfferResponseDto>> GetAllAsync();
    Task<JobOfferResponseDto> AddAsync(JobOfferCreateDto dto);
}
