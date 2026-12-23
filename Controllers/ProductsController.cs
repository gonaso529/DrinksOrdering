using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Common;
using DrinksOrdering.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DrinksOrdering.DTOs.Responses.Product;
using DrinksOrdering.DTOs.Requests.Product;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace DrinksOrdering.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController(AppDbContext db, ICurrentTenantService currentTenant) : ControllerBase
    {
        private int? tenantId => currentTenant.EstablishmentId;

        [Authorize]
        [HttpPost("AddProduct")]
        public async Task<IActionResult> CreateProduct(
            ProductRequest request,
            CancellationToken ct)
        {
            if (tenantId == null)
                return Forbid();

            if (request.Price < 0 || string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest(
                    ApiResponse<object>.Fail(
                        "Nombre y precio válido son obligatorios."));
            }

            var categoryExists = await db.Categories.AnyAsync(
                c => c.Id == request.CategoryId &&
                     c.EstablishmentId == tenantId.Value,
                ct);

            if (!categoryExists)
            {
                return BadRequest(
                    ApiResponse<object>.Fail(
                        "Categoría inexistente."));
            }

            var entity = new Product
            {
                EstablishmentId = tenantId.Value,
                CategoryId = request.CategoryId,
                Name = request.Name.Trim(),
                Description = request.Description,
                ImageUrl = request.ImageUrl,
                Price = request.Price,
                IsAvailable = request.IsAvailable
            };

            db.Products.Add(entity);
            await db.SaveChangesAsync(ct);

            var response = new ProductResponse
            {
                Id = entity.Id,
                CategoryId = entity.CategoryId,
                Name = entity.Name,
                Description = entity.Description,
                ImageUrl = entity.ImageUrl,
                Price = entity.Price,
                IsAvailable = entity.IsAvailable
            };

            return StatusCode(
                StatusCodes.Status201Created,
                ApiResponse<ProductResponse>.Ok(
                    response,
                    "El producto se creó correctamente."));
        }

        [HttpGet("GetProduct/{id}")]
        public async Task<IActionResult> GetProduct(
            int id,
            CancellationToken ct)
        {
            if (tenantId == null)
                return Forbid();

            var entity = await db.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.Id == id &&
                         p.EstablishmentId == tenantId.Value,
                    ct);

            if (entity == null)
            {
                return NotFound(
                    ApiResponse<object>.Fail(
                        "Producto inexistente."));
            }

            var response = new ProductResponse
            {
                Id = entity.Id,
                CategoryId = entity.CategoryId,
                Name = entity.Name,
                Description = entity.Description,
                ImageUrl = entity.ImageUrl,
                Price = entity.Price,
                IsAvailable = entity.IsAvailable
            };

            return Ok(
                ApiResponse<ProductResponse>.Ok(
                    response,
                    "Producto obtenido correctamente."));
        }

        [HttpPut("UpdateProduct/{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            [FromBody] ProductRequest request,
            CancellationToken ct)
        {
            if (tenantId == null)
                return Forbid();

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest(
                    ApiResponse<object>.Fail(
                        "El nombre del producto es obligatorio."));
            }

            if (request.Price < 0)
            {
                return BadRequest(
                    ApiResponse<object>.Fail(
                        "El precio no puede ser negativo."));
            }

            var entity = await db.Products
                .FirstOrDefaultAsync(
                    p => p.Id == id &&
                         p.EstablishmentId == tenantId.Value,
                    ct);

            if (entity == null)
            {
                return NotFound(
                    ApiResponse<object>.Fail(
                        "Producto inexistente."));
            }

            var categoryExists = await db.Categories.AnyAsync(
                c => c.Id == request.CategoryId &&
                     c.EstablishmentId == tenantId.Value,
                ct);

            if (!categoryExists)
            {
                return BadRequest(
                    ApiResponse<object>.Fail(
                        "Categoría inexistente."));
            }

            entity.CategoryId = request.CategoryId;
            entity.Name = request.Name.Trim();
            entity.Description = request.Description;
            entity.ImageUrl = request.ImageUrl;
            entity.Price = request.Price;
            entity.IsAvailable = request.IsAvailable;

            await db.SaveChangesAsync(ct);

            var response = new ProductResponse
            {
                Id = entity.Id,
                CategoryId = entity.CategoryId,
                Name = entity.Name,
                Description = entity.Description,
                ImageUrl = entity.ImageUrl,
                Price = entity.Price,
                IsAvailable = entity.IsAvailable
            };

            return Ok(
                ApiResponse<ProductResponse>.Ok(
                    response,
                    "Producto actualizado correctamente."));
        }

        [Authorize]
        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(
            int id,
            CancellationToken ct)
        {
            if (tenantId == null)
                return Forbid();

            try
            {
                var entity = await db.Products
                    .FirstOrDefaultAsync(
                        p => p.Id == id &&
                             p.EstablishmentId == tenantId.Value,
                        ct);

                if (entity == null)
                {
                    return NotFound(
                        ApiResponse<object>.Fail(
                            "Producto inexistente."));
                }

                db.Products.Remove(entity);
                await db.SaveChangesAsync(ct);

                return Ok(
                    ApiResponse<object>.Ok(
                        new { Id = id },
                        "Producto eliminado correctamente."));
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail(
                        "Ocurrió un error al intentar eliminar el producto."));
            }
        }

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts(
            CancellationToken ct)
        {
            if (tenantId == null)
                return Forbid();

            var entities = await db.Products
                .AsNoTracking()
                .Where(p =>
                    p.EstablishmentId == tenantId.Value &&
                    p.IsAvailable)
                .OrderBy(p => p.Name)
                .ToListAsync(ct);

            var response = entities.Select(entity => new ProductResponse
            {
                Id = entity.Id,
                CategoryId = entity.CategoryId,
                Name = entity.Name,
                Description = entity.Description,
                ImageUrl = entity.ImageUrl,
                Price = entity.Price,
                IsAvailable = entity.IsAvailable
            }).ToList();

            return Ok(
                ApiResponse<List<ProductResponse>>.Ok(
                    response,
                    "Productos obtenidos correctamente."));
        }

        [HttpGet("GetProductsByCategory/{categoryId}")]
        public async Task<IActionResult> GetProductsByCategory(
            int categoryId,
            CancellationToken ct)
        {
            if (tenantId == null)
                return Forbid();

            var categoryExists = await db.Categories.AnyAsync(
                c => c.Id == categoryId &&
                     c.EstablishmentId == tenantId.Value,
                ct);

            if (!categoryExists)
            {
                return NotFound(
                    ApiResponse<object>.Fail(
                        "Categoría inexistente."));
            }

            var entities = await db.Products
                .AsNoTracking()
                .Where(p =>
                    p.CategoryId == categoryId &&
                    p.EstablishmentId == tenantId.Value &&
                    p.IsAvailable)
                .OrderBy(p => p.Name)
                .ToListAsync(ct);

            var response = entities.Select(entity => new ProductResponse
            {
                Id = entity.Id,
                CategoryId = entity.CategoryId,
                Name = entity.Name,
                Description = entity.Description,
                ImageUrl = entity.ImageUrl,
                Price = entity.Price,
                IsAvailable = entity.IsAvailable
            }).ToList();

            return Ok(
                ApiResponse<List<ProductResponse>>.Ok(
                    response,
                    "Productos de la categoría obtenidos correctamente."));
        }
    }
}
