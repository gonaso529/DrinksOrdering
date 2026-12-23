using DrinksOrdering.DTOs.Common;
using DrinksOrdering.DTOs.Responses;
using DrinksOrdering.Models;
using Microsoft.AspNetCore.Mvc;
using DrinksOrdering.Data;
using Microsoft.EntityFrameworkCore;
using DrinksOrdering.DTOs.Responses.Product;
using DrinksOrdering.DTOs.Requests.Category;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace DrinksOrdering.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController(AppDbContext db, ICurrentTenantService currentTenant) : ControllerBase 
    {
        private int? TenantId => currentTenant.EstablishmentId;
        
        [Authorize]
        [HttpPost("AddCategory")]
        public async Task<IActionResult> CreateCategory(
            CategoryRequest request,
            CancellationToken ct)
        {
            if (TenantId == null)
                return Forbid();

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest(
                    ApiResponse<object>.Fail(
                        "El nombre de la categoría es obligatorio."));
            }

            try
            {
                var entity = new Category
                {
                    EstablishmentId = TenantId.Value,
                    Name = request.Name.Trim(),
                    SortOrder = request.SortOrder
                };

                db.Categories.Add(entity);
                await db.SaveChangesAsync(ct);

                var response = new CategoryResponse
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    SortOrder = entity.SortOrder
                };

                return StatusCode(
                    StatusCodes.Status201Created,
                    ApiResponse<CategoryResponse>.Ok(
                        response,
                        "La categoría se creó correctamente."));
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail(
                        "Ocurrió un error al intentar crear la categoría."));
            }
        }

        [HttpGet("GetCategory/{id}")]
        public async Task<IActionResult> GetCategory(
            int id,
            CancellationToken ct)
        {
            if (TenantId == null)
                return Forbid();

            var entity = await db.Categories
                .AsNoTracking()
                .Include(c => c.Products.Where(
                    p => p.EstablishmentId == TenantId.Value))
                .FirstOrDefaultAsync(
                    c => c.Id == id &&
                         c.EstablishmentId == TenantId.Value,
                    ct);

            if (entity == null)
            {
                return NotFound(
                    ApiResponse<object>.Fail(
                        "Categoría inexistente."));
            }

            var response = new CategoryResponse
            {
                Id = entity.Id,
                Name = entity.Name,
                SortOrder = entity.SortOrder,
                Products = entity.Products.Select(p => new ProductResponse
                {
                    Id = p.Id,
                    CategoryId = p.CategoryId,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    IsAvailable = p.IsAvailable
                }).ToList()
            };

            return Ok(
                ApiResponse<CategoryResponse>.Ok(
                    response,
                    "Categoría obtenida correctamente."));
        }

        [Authorize]
        [HttpPut("UpdateCategory/{id}")]
        public async Task<IActionResult> UpdateCategory(
            int id,
            [FromBody] CategoryRequest request,
            CancellationToken ct)
        {
            if (TenantId == null)
                return Forbid();

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest(
                    ApiResponse<object>.Fail(
                        "El nombre de la categoría es obligatorio."));
            }

            var entity = await db.Categories
                .FirstOrDefaultAsync(
                    c => c.Id == id &&
                         c.EstablishmentId == TenantId.Value,
                    ct);

            if (entity == null)
            {
                return NotFound(
                    ApiResponse<object>.Fail(
                        "Categoría inexistente."));
            }

            entity.Name = request.Name.Trim();
            entity.SortOrder = request.SortOrder;

            await db.SaveChangesAsync(ct);

            var response = new CategoryResponse
            {
                Id = entity.Id,
                Name = entity.Name,
                SortOrder = entity.SortOrder
            };

            return Ok(
                ApiResponse<CategoryResponse>.Ok(
                    response,
                    "Categoría actualizada correctamente."));
        }

        [Authorize]
        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(
            int id,
            CancellationToken ct)
        {
            if (TenantId == null)
                return Forbid();

            try
            {
                var entity = await db.Categories
                    .FirstOrDefaultAsync(
                        c => c.Id == id &&
                             c.EstablishmentId == TenantId.Value,
                        ct);

                if (entity == null)
                {
                    return NotFound(
                        ApiResponse<object>.Fail(
                            "Categoría inexistente."));
                }

                var hasProducts = await db.Products.AnyAsync(
                    p => p.CategoryId == id &&
                         p.EstablishmentId == TenantId.Value,
                    ct);

                if (hasProducts)
                {
                    return BadRequest(
                        ApiResponse<object>.Fail(
                            "No se puede eliminar la categoría porque tiene productos asociados."));
                }

                db.Categories.Remove(entity);
                await db.SaveChangesAsync(ct);

                return Ok(
                    ApiResponse<object>.Ok(
                        new { Id = entity.Id },
                        "Categoría eliminada correctamente."));
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail(
                        "Ocurrió un error al intentar eliminar la categoría."));
            }
        }

        [HttpGet("GetCategories")]
        public async Task<IActionResult> GetCategories(
            CancellationToken ct)
        {
            if (TenantId == null)
                return Forbid();

            var entities = await db.Categories
                .AsNoTracking()
                .Where(c => c.EstablishmentId == TenantId.Value)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .ToListAsync(ct);

            var response = entities.Select(entity => new CategoryResponse
            {
                Id = entity.Id,
                Name = entity.Name,
                SortOrder = entity.SortOrder
            }).ToList();

            return Ok(
                ApiResponse<List<CategoryResponse>>.Ok(
                    response,
                    "Categorías obtenidas correctamente."));
        }
    }  
}
