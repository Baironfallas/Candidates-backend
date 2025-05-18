using Microsoft.AspNetCore.Mvc;
using Services.Auth;
using Services.Dtos.user;

namespace ApiCandidates.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto loginUserDto)
        {
            try
            {
                var token = await _authService.LoginAsync(loginUserDto);
                return Ok(new { token }); // ✅ JSON con clave "token"
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

    }
}
