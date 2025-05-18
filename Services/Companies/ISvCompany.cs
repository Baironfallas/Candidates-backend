using Entities;
using Services.Dtos.company;

namespace Services.Companies
{
    public interface ISvCompany
    {

        Task<IEnumerable<CompanyResponseDto>> GetAllAsync();
        Task<CompanyResponseDto> AddAsync(CreateCompanyDto dto);

    }
}
