using Microsoft.AspNetCore.Mvc;
using Services.Dtos.UserSkills;
using Services.UserSkills;

namespace ApiCandidates.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserSkillsController : ControllerBase
    {
        private readonly IUserSkillService _svc;
        public UserSkillsController(IUserSkillService svc) => _svc = svc;


        [HttpGet("{candidateId}/skills")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<UserSkillReadDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<IEnumerable<UserSkillReadDto>>> Get(int candidateId)
        {
            var skills = await _svc.GetSkillsByUserAsync(candidateId);
            if (skills == null || !skills.Any())
                return NotFound($"No se encontraron habilidades para el candidato {candidateId}.");

            return Ok(skills);
        }


        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Post([FromBody] UserSkillCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ok = await _svc.AssociateSkillAsync(dto);
            if (!ok)
                return BadRequest("No se pudo asociar la habilidad al candidato.");

            return Ok();
        }



        [HttpDelete("{candidateId}/skill/{skillId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> Delete(int candidateId, int skillId)
        {
            var ok = await _svc.RemoveSkillAsync(candidateId, skillId);
            if (!ok)
                return NotFound("La asociación no existe.");

            return Ok();
        }


       
    }
}
