using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Common;
using DrinksOrdering.DTOs.Responses;
using DrinksOrdering.DTOs.Responses.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Controllers;

[ApiController]
[Route("api/menu")]
public class MenuController(AppDbContext db) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("GetMenu/{establishmentId}")]
    public async Task<IActionResult> GetMenu(int establishmentId, CancellationToken ct)
    {
        if (establishmentId <= 0)
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                    "El establecimiento indicado no es válido."
                )
            );
        }

        var entities = await db.Categories
            .AsNoTracking()
            .Where(c => c.EstablishmentId == establishmentId)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryResponse
            {
                Id = c.Id,
                Name = c.Name,
                SortOrder = c.SortOrder,
                Products = c.Products
                    .Where(p =>
                        p.EstablishmentId == establishmentId &&
                        p.IsAvailable)
                    .OrderBy(p => p.Name)
                    .Select(p => new ProductResponse
                    {
                        Id = p.Id,
                        CategoryId = p.CategoryId,
                        Name = p.Name,
                        Description = p.Description,
                        ImageUrl = p.ImageUrl,
                        Price = p.Price,
                        IsAvailable = p.IsAvailable
                    }).ToList()
            })
            .ToListAsync(ct);

        return Ok(
            ApiResponse<List<CategoryResponse>>.Ok(
                entities,
                "Menú obtenido correctamente."
            )
        );
    }


}
