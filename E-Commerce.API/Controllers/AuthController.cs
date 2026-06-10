using Microsoft.AspNetCore.Mvc;
using E_Commerce.BLL;
using E_Commerce.Common;

namespace E_Commerce.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthManager _authManager;

        public AuthController(IAuthManager authManager)
        {
            _authManager = authManager;
        }


        [HttpPost("register")]
        public async Task<ActionResult<GeneralResult<AuthResponseDto>>> Register(RegisterRequestDto registerRequestDto)
        {
            var result = await _authManager.RegisterAsync(registerRequestDto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }


        [HttpPost("login")]
        public async Task<ActionResult<GeneralResult<AuthResponseDto>>> Login(LoginRequestDto loginRequestDto)
        {
            var result = await _authManager.LoginAsync(loginRequestDto);

            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

    }
}