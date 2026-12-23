using DrinksOrdering.DTOs.Common;
using DrinksOrdering.DTOs.Requests.Product;
using DrinksOrdering.DTOs.Responses.Product;
using DrinksOrdering.Services;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrinksOrdering.Controllers;

[ApiController]
[Authorize]
[Route("api/products")]
public class ProductsController(
    IProductsService productsService,
    ICurrentTenantService currentTenant) : ControllerBase
{
    private int? TenantId => currentTenant.EstablishmentId;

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
}
