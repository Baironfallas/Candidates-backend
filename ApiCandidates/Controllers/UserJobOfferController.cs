using Microsoft.AspNetCore.Mvc;
using Services.UserJobOffers;
using Services.Dtos.jobOffer;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserJobOfferController : ControllerBase
    {
        private readonly ISvUserJobOffer _service;

        public UserJobOfferController(ISvUserJobOffer service)
        {
            _service = service;
        }

        [HttpPost("postulate")]
        public async Task<IActionResult> Postulate([FromQuery] int userId, [FromQuery] int jobOfferId)
        {
            await _service.PostulateAsync(userId, jobOfferId);
            return Ok("Postulación realizada con éxito.");
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<JobOfferResponseDto>>> GetUserOffers(int userId)
        {
            var offers = await _service.GetUserJobOffersAsync(userId);
            return Ok(offers);
        }

        [HttpDelete("{userId}/offer/{jobOfferId}")]
        public async Task<IActionResult> DeletePostulation(int userId, int jobOfferId)
        {
            await _service.DeletePostulationAsync(userId, jobOfferId);
            return Ok("Postulación eliminada correctamente.");
        }
        [HttpGet("matching-any-skill/{userId}")]
        public async Task<IActionResult> GetOffersByAnySkill(int userId)
        {
            var result = await _service.GetOffersMatchingUserSkillsAsync(userId);
            return Ok(result);
        }

    }
}
