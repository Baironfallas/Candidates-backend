using Microsoft.AspNetCore.Mvc;
using Services.Dtos.Skills;
using Services.Skills;

namespace ApiCandidates.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly ISkillService _service;

    public SkillsController(ISkillService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SkillDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }
}
