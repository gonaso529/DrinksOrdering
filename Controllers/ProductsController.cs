using DrinksOrdering.DTOs.Common;
using DrinksOrdering.DTOs.Requests.Product;
using DrinksOrdering.DTOs.Responses.Product;
using DrinksOrdering.Models;
using DrinksOrdering.Services;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Controllers;

[ApiController]
[Authorize]
[Route("api/products")]
public class ProductsController(
    IProductService productsService,
    ICurrentTenantService currentTenant) : ControllerBase
{
    private int? TenantId => currentTenant.EstablishmentId;
    private const long MaxImageBytes = 5 * 1024 * 1024;

    [Authorize(Roles = "Admin")]
    [HttpPost("AddProduct")]
    public async Task<IActionResult> CreateProduct(
        ProductRequest request,
        CancellationToken ct)
    {
        if (TenantId == null)
            return Forbid();

        try
        {
            var result = await productsService.CreateAsync(
                request,
                TenantId.Value,
                ct);

            return result.Status switch
            {
                ProductOperationStatus.Created => StatusCode(
                    StatusCodes.Status201Created,
                    ApiResponse<ProductResponse>.Ok(
                        result.Product!,
                        "El producto se creó correctamente.")),

                ProductOperationStatus.CategoryNotFound => BadRequest(
                    ApiResponse<object>.Fail(
                        "Categoría inexistente.")),

                ProductOperationStatus.EstablishmentInactive => Forbid(),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("BulkCreate")]
    public async Task<IActionResult> BulkCreate(
        [FromBody] List<ProductRequest> requests,
        CancellationToken ct)
    {
        if (TenantId == null)
            return Forbid();

        try
        {
            var result = await productsService.CreateManyAsync(
                requests,
                TenantId.Value,
                ct);

            return result.Status switch
            {
                ProductOperationStatus.Created => StatusCode(
                    StatusCodes.Status201Created,
                    ApiResponse<object>.Ok(
                        new { result.CreatedCount },
                        $"Se cargaron {result.CreatedCount} productos.")),

                ProductOperationStatus.EstablishmentInactive => Forbid(),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }

    [HttpGet("GetProduct/{id}")]
    public async Task<IActionResult> GetProduct(
        int id,
        CancellationToken ct)
    {
        if (TenantId == null)
            return Forbid();

        var result = await productsService.GetByIdAsync(
            id,
            TenantId.Value,
            ct);

        if (result == null)
        {
            return NotFound(
                ApiResponse<object>.Fail(
                    "Producto inexistente."));
        }

        return Ok(
            ApiResponse<ProductResponse>.Ok(
                result,
                "Producto obtenido correctamente."));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("UpdateProduct/{id}")]
    public async Task<IActionResult> UpdateProduct(
        int id,
        [FromBody] ProductRequest request,
        CancellationToken ct)
    {
        if (TenantId == null)
            return Forbid();

        try
        {
            var result = await productsService.UpdateAsync(
                id,
                request,
                TenantId.Value,
                ct);

            return result.Status switch
            {
                ProductOperationStatus.Updated => Ok(
                    ApiResponse<ProductResponse>.Ok(
                        result.Product!,
                        "Producto actualizado correctamente.")),

                ProductOperationStatus.NotFound => NotFound(
                    ApiResponse<object>.Fail(
                        "Producto inexistente.")),

                ProductOperationStatus.CategoryNotFound => BadRequest(
                    ApiResponse<object>.Fail(
                        "Categoría inexistente.")),

                ProductOperationStatus.EstablishmentInactive => Forbid(),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteProduct/{id}")]
    public async Task<IActionResult> DeleteProduct(
        int id,
        CancellationToken ct)
    {
        if (TenantId == null)
            return Forbid();

        var result = await productsService.DeleteAsync(
            id,
            TenantId.Value,
            ct);

        return result.Status switch
        {
            ProductOperationStatus.Deleted => Ok(
                ApiResponse<object>.Ok(
                    new { Id = id },
                    "Producto eliminado correctamente.")),

            ProductOperationStatus.NotFound => NotFound(
                ApiResponse<object>.Fail(
                    "Producto inexistente.")),

            ProductOperationStatus.EstablishmentInactive => Forbid(),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpGet("GetProducts")]
    public async Task<IActionResult> GetProducts(
        CancellationToken ct)
    {
        if (TenantId == null)
            return Forbid();

        var result = await productsService.GetAllAsync(
            TenantId.Value,
            ct);

        if (result == null)
            return Forbid();

        return Ok(
            ApiResponse<List<ProductResponse>>.Ok(
                result,
                "Productos obtenidos correctamente."));
    }

    [HttpGet("GetProductsByCategory/{categoryId}")]
    public async Task<IActionResult> GetProductsByCategory(
        int categoryId,
        CancellationToken ct)
    {
        if (TenantId == null)
            return Forbid();

        var result = await productsService.GetByCategoryAsync(
            categoryId,
            TenantId.Value,
            ct);

        if (result == null)
        {
            return NotFound(
                ApiResponse<object>.Fail(
                    "Categoría inexistente."));
        }

        return Ok(
            ApiResponse<List<ProductResponse>>.Ok(
                result,
                "Productos de la categoría obtenidos correctamente."));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("UploadImage")]
    [RequestSizeLimit(MaxImageBytes + 1024 * 1024)]
    public async Task<IActionResult> UploadImage(IFormFile file,
        [FromServices] IWebHostEnvironment environment,
        CancellationToken ct)
    {
        if (file == null || file.Length == 0 || file.Length > MaxImageBytes)
            return BadRequest(ApiResponse<object>.Fail("Elegí una imagen de hasta 5 MB."));

        // Se valida el contenido del archivo, no solo su nombre.
        var header = new byte[12];
        await using (var input = file.OpenReadStream())
            await input.ReadAtLeastAsync(header, header.Length, false, ct);

        string? extension =
            header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF ? ".jpg" :
            header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 ? ".png" :
            header[0] == 'R' && header[1] == 'I' && header[8] == 'W' && header[9] == 'E' ? ".webp" :
            null;

        if (extension == null)
            return BadRequest(ApiResponse<object>.Fail("Solo se admiten imágenes JPG, PNG o WEBP."));

        var folder = Path.Combine(environment.ContentRootPath, "wwwroot", "images");
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid():N}{extension}";

        await using (var output = System.IO.File.Create(Path.Combine(folder, name)))
            await file.CopyToAsync(output, ct);

        var imageUrl = $"{Request.Scheme}://{Request.Host}/images/{name}";

        return Ok(ApiResponse<object>.Ok(new { imageUrl }, "Imagen guardada."));
    }
}
