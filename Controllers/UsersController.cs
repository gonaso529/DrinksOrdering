using DrinksOrdering.DTOs.Requests.Users;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DrinksOrdering.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService userService;
        private readonly IWebHostEnvironment environment;

        public UsersController(
            IUsersService userService,
            IWebHostEnvironment environment)
        {
            this.userService = userService;
            this.environment = environment;
        }

        // Endpoint temporal para inicializar el primer administrador.
        [AllowAnonymous]
        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request, CancellationToken ct)
        {
            // Este endpoint no debe estar disponible en producción.
            if (!environment.IsDevelopment())
                return NotFound();

            var result = await userService.CreateUserAsync(
                request,
                ct);

            if (result == null)
            {
                return Conflict(new
                {
                    success = false,
                    message = "No se pudo crear el usuario. Verificá que el establecimiento exista, esté activo y no tenga usuarios registrados."
                });
            }

            return Ok(new
            {
                success = true,
                message = "usuario creado correctamente.",
                data = result
            });
        }
    }
}
