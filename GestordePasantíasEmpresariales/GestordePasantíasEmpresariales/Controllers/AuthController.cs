using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using GestordePasantiasEmpresariales.Application.Contracts;
using GestordePasantiasEmpresariales.Application.DTOs.Auth;
using GestordePasantíasEmpresariales.Security;

namespace GestordePasantíasEmpresariales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly JwtTokenService _tokenService;

        public AuthController(
            IAuthService authService,
            JwtTokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        [AllowAnonymous]
        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto loginDto)
        {
            var user = await _authService
                .ValidateCredentialsAsync(loginDto);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Correo o contraseña incorrectos."
                });
            }

            var response = _tokenService.GenerateToken(user);

            return Ok(response);
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("verify")]
        public IActionResult Verify()
        {
            return Ok(new
            {
                authenticated = true,
                name = User.Identity?.Name,
                message = "Sesion valida."
            });
        }
    }
}
