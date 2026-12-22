using DrinksOrdering.Data;
using DrinksOrdering.DTOs;
using DrinksOrdering.Models;
using Microsoft.AspNetCore.Mvc;

namespace DrinksOrdering.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionsController(AppDbContext db) : ControllerBase
{
    [HttpPost("CreateToken")]
    public async Task<IActionResult> CreateToken(CancellationToken ct)
    {
        var session = new CustomerSession();
        db.CustomerSessions.Add(session);
        await db.SaveChangesAsync(ct);
        return Ok(new CreateSessionResponse(session.Token));
    }
}
