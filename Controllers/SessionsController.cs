using DrinksOrdering.Data;
using DrinksOrdering.DTOs;
using DrinksOrdering.DTOs.Common;
using DrinksOrdering.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionsController(AppDbContext db) : ControllerBase
{
    [HttpPost("CreateToken")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateToken(
    [FromQuery] int establishmentId,
    CancellationToken ct)
    {
        if (establishmentId <= 0)
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                    "El establecimiento es obligatorio."));
        }

        var establishmentExists = await db.Establishments
            .AnyAsync(
                e => e.Id == establishmentId && e.IsActive,
                ct);

        if (!establishmentExists)
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                    "El establecimiento no existe o está inactivo."));
        }

        var session = new CustomerSession
        {
            EstablishmentId = establishmentId
        };

        db.CustomerSessions.Add(session);

        await db.SaveChangesAsync(ct);

        return Ok(
            new CreateSessionResponse(session.Token));
    }
}
