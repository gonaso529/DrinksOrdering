using DrinksOrdering.DTOs.Common;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrinksOrdering.DTOs.Requests.Tabs;

[ApiController]
[Route("api/tabs")]
[Authorize]
public class TabsController : ControllerBase
{
    private readonly ITabService _tabs;

    public TabsController(ITabService tabs)
    {
        _tabs = tabs;
    }

    // Para la pantalla del cliente
    [AllowAnonymous]
    [HttpGet("GetTabs/{establishmentId:int}")]
    public async Task<IActionResult> GetTabs(int establishmentId)
    {
        if (establishmentId <= 0)
        {
            return BadRequest(
                ApiResponse<List<TabDto>>.Fail(
                    "El establecimiento indicado no es válido."
                )
            );
        }

        var tabs = await _tabs.GetPublicAsync(establishmentId);

        return Ok(
            ApiResponse<List<TabDto>>.Ok(
                tabs,
                "Tabs obtenidos correctamente."
            )
        );
    }

    // Para el administrador
    [HttpGet("GetMyTabs")]
    public async Task<IActionResult> GetMyTabs()
    {
        var tabs = await _tabs.GetMineAsync();

        return Ok(
            ApiResponse<List<TabDto>>.Ok(
                tabs,
                "Tabs obtenidos correctamente."
            )
        );
    }

    [HttpPost("CreateTab")]
    public async Task<IActionResult> CreateTab([FromBody] CreateTabDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Key) || string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(ApiResponse<TabDto>.Fail("La clave y el nombre son obligatorios."));

        var tab = await _tabs.CreateAsync(dto);

        if (tab is null)
            return BadRequest(ApiResponse<TabDto>.Fail("Ya existe un tab con esa clave."));

        return Ok(ApiResponse<TabDto>.Ok(tab, "Tab creado correctamente."));
    }

    // Actualizar tab
    [HttpPut("UpdateTab/{id:int}")]
    public async Task<IActionResult> UpdateTab(
        int id,
        [FromBody] UpdateTabDto dto)
    {
        if (id <= 0)
        {
            return BadRequest(
                ApiResponse<bool>.Fail(
                    "El identificador del tab no es válido."
                )
            );
        }

        var updated = await _tabs.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(
                ApiResponse<bool>.Fail(
                    "No se encontró el tab o no se pudo actualizar."
                )
            );
        }

        return Ok(
            ApiResponse<bool>.Ok(
                true,
                "Tab actualizado correctamente."
            )
        );
    }

    // Eliminar tab
    [HttpDelete("DeleteTab/{id:int}")]
    public async Task<IActionResult> DeleteTab(int id)
    {
        if (id <= 0)
        {
            return BadRequest(
                ApiResponse<bool>.Fail(
                    "El identificador del tab no es válido."
                )
            );
        }

        var deleted = await _tabs.DeleteAsync(id);

        if (!deleted)
        {
            return BadRequest(
                ApiResponse<bool>.Fail(
                    "El tab no existe o no se puede eliminar."
                )
            );
        }

        return Ok(
            ApiResponse<bool>.Ok(
                true,
                "Tab eliminado correctamente."
            )
        );
    }
}
