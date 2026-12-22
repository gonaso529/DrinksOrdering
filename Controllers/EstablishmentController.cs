using DrinksOrdering.DTOs.Requests.Establishment;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DrinksOrdering.Controllers
{
    [Route("api/establishment")]
    [ApiController]
    public class EstablishmentController : ControllerBase
    {
        private readonly IEstablishmentService establishmentService;
        private readonly IWebHostEnvironment environment;

        public EstablishmentController(
            IEstablishmentService establishmentService,
            IWebHostEnvironment environment)
        {
            this.establishmentService = establishmentService;
            this.environment = environment;
        }

        // Endpoint temporal para pruebas.
        [AllowAnonymous]
        [HttpPost("CreateEstablishmentAsync")]
        public async Task<IActionResult> CreateEstablishmentAsync(
            [FromBody] CreateEstablishmentRequest request,
            CancellationToken ct)
        {
            // No permitir altas públicas de bares en producción.
            if (!environment.IsDevelopment())
                return NotFound();

            var result = await establishmentService.CreateEstablishmentAsync(
                request,
                ct);

            return StatusCode(
                StatusCodes.Status201Created,
                new
                {
                    success = true,
                    message = "Establecimiento creado correctamente.",
                    data = result
                });
        }
    }
}
