using ApiCandidates.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Dtos.JobOffers;
using Services.UserJobOffers;

namespace ApiCandidates.Controllers;

// Job applications of the authenticated user (taken from the JWT, never from the request).
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserJobOffersController : ControllerBase
{
    private readonly IUserJobOfferService _service;

    public UserJobOffersController(IUserJobOfferService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<JobOfferResponseDto>>> GetMyApplications()
    {
        return Ok(await _service.GetUserJobOffersAsync(User.GetUserId()));
    }

    [HttpGet("matching-skills")]
    public async Task<ActionResult<IEnumerable<JobOfferResponseDto>>> GetMatchingOffers()
    {
        return Ok(await _service.GetOffersMatchingUserSkillsAsync(User.GetUserId()));
    }

    [HttpPost("{jobOfferId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Apply(int jobOfferId)
    {
        await _service.ApplyAsync(User.GetUserId(), jobOfferId);
        return NoContent();
    }

    [HttpDelete("{jobOfferId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteApplication(int jobOfferId)
    {
        await _service.DeleteApplicationAsync(User.GetUserId(), jobOfferId);
        return NoContent();
    }
}
