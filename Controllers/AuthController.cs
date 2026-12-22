using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Requests.Auth;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DrinksOrdering.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            if (request.EstablishmentId <= 0 ||
                string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Los datos de acceso son obligatorios."
                });
            }

            var result = await authService.LoginAsync(request, ct);

            if (result == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Credenciales incorrectas."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Inicio de sesión exitoso.",
                data = result
            });
        }
    }
}
