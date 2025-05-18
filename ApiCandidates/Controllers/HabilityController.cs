using Microsoft.AspNetCore.Mvc;
using Services.Habilities;         
using Services.Dtos.Hability;      

namespace ApiCandidates.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HabilityController : ControllerBase
    {
        private readonly IHabilityService _habilityService;

        public HabilityController(IHabilityService habilityService)
        {
            _habilityService = habilityService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<HabilityDto>), 200)]
        public async Task<ActionResult<IEnumerable<HabilityDto>>> GetAll()
        {
            var list = await _habilityService.GetAllAsync();
            return Ok(list);
        }
    }
}
