using DrinksOrdering.DTOs.Common;
using DrinksOrdering.DTOs.Requests.Category;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrinksOrdering.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(
    ICategoriesService categoriesService,
    ICurrentTenantService currentTenant) : ControllerBase
{
    private int? TenantId => currentTenant.EstablishmentId;

    [Authorize]
    [HttpPost("CreateCategory")]
    public async Task<IActionResult> CreateCategory(
        CategoryRequest request,
        CancellationToken ct)
    {
        if (TenantId == null)
            return Forbid();

        try
        {
            var result = await categoriesService.CreateAsync(
                request,
                TenantId.Value,
                ct);

            return StatusCode(
                StatusCodes.Status201Created,
                ApiResponse<object>.Ok(
                    result,
                    "La categoría se creó correctamente."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }

    [AllowAnonymous]
    [HttpGet("GetCategory/{establishmentId}/{id}")]
    public async Task<IActionResult> GetCategory(
        int establishmentId,
        int id,
        CancellationToken ct)
    {
        if (establishmentId <= 0 || id <= 0)
            return BadRequest(
                ApiResponse<object>.Fail(
                    "Los parámetros indicados no son válidos."));

        var result = await categoriesService.GetByIdAsync(
            establishmentId,
            id,
            ct);

        if (result == null)
            return NotFound(
                ApiResponse<object>.Fail(
                    "Categoría inexistente."));

        return Ok(
            ApiResponse<object>.Ok(
                result,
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

        try
        {
            var result = await categoriesService.UpdateAsync(
                id,
                TenantId.Value,
                request,
                ct);

            if (result == null)
                return NotFound(
                    ApiResponse<object>.Fail(
                        "Categoría inexistente."));

            return Ok(
                ApiResponse<object>.Ok(
                    result,
                    "Categoría actualizada correctamente."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }

    [Authorize]
    [HttpDelete("DeleteCategory/{id}")]
    public async Task<IActionResult> DeleteCategory(
        int id,
        CancellationToken ct)
    {
        if (TenantId == null)
            return Forbid();

        var result = await categoriesService.DeleteAsync(
            id,
            TenantId.Value,
            ct);

        return result switch
        {
            CategoryDeleteResult.Deleted => Ok(
                ApiResponse<object>.Ok(
                    new { Id = id },
                    "Categoría eliminada correctamente.")),

            CategoryDeleteResult.NotFound => NotFound(
                ApiResponse<object>.Fail(
                    "Categoría inexistente.")),

            CategoryDeleteResult.HasProducts => BadRequest(
                ApiResponse<object>.Fail(
                    "No se puede eliminar la categoría porque tiene productos asociados.")),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [AllowAnonymous]
    [HttpGet("GetCategories/{establishmentId}")]
    public async Task<IActionResult> GetCategories(
        int establishmentId,
        CancellationToken ct)
    {
        if (establishmentId <= 0)
            return BadRequest(
                ApiResponse<object>.Fail(
                    "El establecimiento indicado no es válido."));

        var result = await categoriesService.GetAllAsync(
            establishmentId,
            ct);

        if (result == null)
            return NotFound(
                ApiResponse<object>.Fail(
                    "Establecimiento inexistente o inactivo."));

        return Ok(
            ApiResponse<object>.Ok(
                result,
                "Categorías obtenidas correctamente."));
    }
}
