using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Common;
using DrinksOrdering.DTOs.Responses;
using DrinksOrdering.DTOs.Responses.Product;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Controllers;

[ApiController]
[Route("api/menu")]
public class MenuController(AppDbContext db) : ControllerBase
{
    [HttpGet("GetMenu")]
    public async Task<IActionResult> GetMenu(CancellationToken ct)
    {
        var entities = await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryResponse
            {
                Id = c.Id,
                Name = c.Name,
                SortOrder = c.SortOrder,
                Products = c.Products
                    .Where(p => p.IsAvailable)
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
