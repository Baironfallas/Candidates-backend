using Services.Dtos.Companies;

namespace Services.Companies;

public interface ICompanyService
{
    Task<IEnumerable<CompanyResponseDto>> GetAllAsync();
    Task<CompanyResponseDto> AddAsync(CreateCompanyDto dto);
}
