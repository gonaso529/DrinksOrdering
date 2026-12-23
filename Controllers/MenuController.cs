using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Common;
using DrinksOrdering.DTOs.Responses;
using DrinksOrdering.DTOs.Responses.Product;
using DrinksOrdering.Services;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Controllers;

[ApiController]
[Route("api/menu")]
public class MenuController(IMenuService menuService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("GetMenu/{establishmentId}")]
    public async Task<IActionResult> GetMenu(
        int establishmentId,
        CancellationToken ct)
    {
        if (establishmentId <= 0)
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                    "El establecimiento indicado no es válido."));
        }

        var result = await menuService.GetMenuAsync(
            establishmentId,
            ct);

        if (result == null)
        {
            return NotFound(
                ApiResponse<object>.Fail(
                    "Establecimiento inexistente o inactivo."));
        }

        return Ok(
            ApiResponse<List<CategoryResponse>>.Ok(
                result,
                "Menú obtenido correctamente."));
    }
}
