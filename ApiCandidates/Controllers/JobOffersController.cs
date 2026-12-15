using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Dtos.JobOffers;
using Services.JobOffers;

namespace ApiCandidates.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobOffersController : ControllerBase
{
    private readonly IJobOfferService _service;

    public JobOffersController(IJobOfferService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<JobOfferResponseDto>>> Get()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpPost]
    [Authorize(Roles = Role.Admin)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<JobOfferResponseDto>> Post([FromBody] JobOfferCreateDto dto)
    {
        var created = await _service.AddAsync(dto);
        return StatusCode(StatusCodes.Status201Created, created);
    }
}
