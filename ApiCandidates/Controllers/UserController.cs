using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Candidate;
using Services.Dtos.user;

namespace ApiCandidates.Controllers;

[ApiController]
[Route("Linkedin/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _service;

    public UserController(IUserService service)
    {
        _service = service;
    }

    [HttpGet ("All")]

    public async Task<ActionResult<IEnumerable<User>>> Get()
    {
        var candidates = await _service.GetAllAsync();
        return Ok(candidates);
    }

    [HttpPost("Add")]
    public async Task<ActionResult<UserResponseDto>> Post([FromBody] CreateUserDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.UserId }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent(); 
    }


}
