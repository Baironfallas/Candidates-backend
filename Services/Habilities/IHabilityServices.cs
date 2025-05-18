
using Services.Dtos.Hability;
namespace Services.Habilities
{
    public interface IHabilityService
    {
        Task<IEnumerable<HabilityDto>> GetAllAsync();
    }
}