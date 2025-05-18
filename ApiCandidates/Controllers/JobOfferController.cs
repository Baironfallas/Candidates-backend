using Microsoft.AspNetCore.Mvc;
using Services.Dtos.jobOffer;
using Services.Offers;

namespace ApiCandidates.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobOffersController : ControllerBase
    {
        private readonly ISvJobOffer _service;

        public JobOffersController(ISvJobOffer service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobOfferResponseDto>>> Get()
        {
            var offers = await _service.GetAllAsync();
            return Ok(offers);
        }

        [HttpPost]
        public async Task<ActionResult<JobOfferResponseDto>> Post([FromBody] JobOfferCreateDto dto)
        {
            var created = await _service.AddAsync(dto);

            return Ok(created);
        }
    }
}
