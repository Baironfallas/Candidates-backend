using Microsoft.AspNetCore.Mvc;
using Services.Dtos.company;
using Services.Companies;

namespace ApiCandidates.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ISvCompany _service;

        public CompanyController(ISvCompany service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompanyResponseDto>>> Get()
        {
            var companies = await _service.GetAllAsync();
            return Ok(companies);
        }

        [HttpPost]
        public async Task<ActionResult<CompanyResponseDto>> Post([FromBody] CreateCompanyDto dto)
        {
            var created = await _service.AddAsync(dto);

            return Ok(created);
        }
    }
}
