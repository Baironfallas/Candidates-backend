using Entities;
using Services.Dtos.jobOffer;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Offers
{
     public interface ISvJobOffer
     {
        Task<IEnumerable<JobOfferResponseDto>> GetAllAsync();
        Task<JobOfferResponseDto> AddAsync(JobOfferCreateDto dto);

     }
}
