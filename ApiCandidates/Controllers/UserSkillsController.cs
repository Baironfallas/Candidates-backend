using ApiCandidates.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Dtos.UserSkills;
using Services.UserSkills;

namespace ApiCandidates.Controllers;

// Skills of the authenticated user (taken from the JWT, never from the request).
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserSkillsController : ControllerBase
{
    private readonly IUserSkillService _service;

    public UserSkillsController(IUserSkillService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserSkillReadDto>>> Get()
    {
        return Ok(await _service.GetSkillsByUserAsync(User.GetUserId()));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Post([FromBody] UserSkillCreateDto dto)
    {
        await _service.AddSkillAsync(User.GetUserId(), dto.SkillId);
        return NoContent();
    }

    [HttpDelete("{skillId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int skillId)
    {
        await _service.RemoveSkillAsync(User.GetUserId(), skillId);
        return NoContent();
    }
}
