using DrinksOrdering.Mappers;
using DrinksOrdering.DTOs.Common;
using DrinksOrdering.DTOs.Responses.Order;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using DrinksOrdering.Enums;
using DrinksOrdering.DTOs.Requests.Orders;
using DrinksOrdering.DTOs.Requests.Paging;
using Microsoft.AspNetCore.Authorization;

namespace DrinksOrdering.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(IOrderService orderService, ICurrentTenantService currentTenantService) : ControllerBase
{
    private int? tenantId => _currentTenantService.EstablishmentId;
    private ICurrentTenantService _currentTenantService = currentTenantService;

    [AllowAnonymous]
    [HttpPost("CreateOrder")]
    public async Task<IActionResult> CreateOrder(
CreateOrderRequest request,
CancellationToken ct)
    {
        try
        {
            var order = await orderService.CreateAsync(request, tenantId, ct);

            var response = OrderMapper.MapOrderResponse(order.Order);

            return StatusCode(
                StatusCodes.Status201Created,
                ApiResponse<OrderResponse>.Ok(
                    response,
                    order.Message
                ));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(
                ApiResponse<object>.Fail(ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(
                ApiResponse<object>.Fail(ex.Message));
        }
    }

    [Authorize]
    [HttpGet("GetAllOrders")]
    public async Task<IActionResult> GetAllOrders(
    [FromQuery] GetOrdersQuery query,
    CancellationToken ct)
    {
        if (tenantId == null)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                ApiResponse<object>.Fail(
                    "El usuario no tiene un establecimiento asociado."
                ));
        }

        if (query.FromUtc.HasValue &&
            query.ToUtc.HasValue &&
            query.FromUtc.Value > query.ToUtc.Value)
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                    "La fecha inicial no puede ser mayor que la fecha final."
                ));
        }

        try
        {
            var orders = await orderService.GetAllOrderAsync(
                query,
                tenantId.Value,
                ct
            );

            var response = new PagedResult<OrderResponse>
            {
                Items = orders.Items
                    .Select(OrderMapper.MapOrderResponse)
                    .ToList(),

                Page = orders.Page,
                PageSize = orders.PageSize,
                TotalCount = orders.TotalCount,
                TotalPages = orders.TotalPages
            };

            return Ok(
                ApiResponse<PagedResult<OrderResponse>>.Ok(
                    response,
                    "Órdenes obtenidas correctamente."
                ));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(
                ApiResponse<object>.Fail(ex.Message));
        }
    }

    [Authorize]
    [HttpGet("GetOrdersById")]
    public async Task<IActionResult> GetOrdersById(
    int id,
    CancellationToken ct)
    {
        if (tenantId == null)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                ApiResponse<object>.Fail(
                    "El usuario no tiene un establecimiento asociado."
                ));
        }

        if (id <= 0)
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                    "El identificador de la orden no es válido."
                ));
        }

        var order = await orderService.GetOrderByIdAsync(
            id,
            tenantId.Value,
            ct
        );

        if (order == null)
        {
            return NotFound(
                ApiResponse<object>.Fail(
                    "La orden no existe."
                ));
        }

        var response = OrderMapper.MapOrderResponse(order);
        response.PublicId = order.PublicId;

        return Ok(
            ApiResponse<OrderResponse>.Ok(
                response,
                "Orden obtenida correctamente."
            ));
    }

    [AllowAnonymous]
    [HttpGet("GetOrderByPublicId/{publicId:guid}")]
    public async Task<IActionResult> GetOrderByPublicId(
    Guid publicId,
    [FromHeader(Name = "X-Session-Token")] Guid sessionToken,
    CancellationToken ct)
    {
        if (publicId == Guid.Empty || sessionToken == Guid.Empty)
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                    "Identificadores inválidos."
                ));
        }

        var order = await orderService.GetOrderByPublicIdAsync(
            publicId,
            sessionToken,
            ct
        );

        if (order == null)
        {
            return NotFound(
                ApiResponse<object>.Fail(
                    "La orden no existe o no tenés autorización para consultarla."
                ));
        }

        var response = OrderMapper.MapOrderResponse(order);
        response.PublicId = order.PublicId;

        return Ok(
            ApiResponse<OrderResponse>.Ok(
                response,
                "Orden obtenida correctamente."
            ));
    }

    [Authorize]
    [HttpPost("UpdateStatusOrder")]
    public async Task<IActionResult> UpdateStatusOrder(
    int id,
    UpdateOrderStatusRequest request,
    CancellationToken ct)
    {
        if (tenantId == null)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                ApiResponse<object>.Fail(
                    "El usuario no tiene un establecimiento asociado."
                ));
        }

        if (id <= 0)
            return BadRequest(
                ApiResponse<object>.Fail("Identificador de orden inválido.")
            );

        if (!Enum.IsDefined(typeof(OrderStatus), request.Status))
            return BadRequest(
                ApiResponse<object>.Fail("Estado de orden inválido.")
            );

        var order = await orderService.UpdateStatusAsync(
            id,
            request.Status,
            tenantId.Value,
            ct
        );

        if (order == null)
            return NotFound(
                ApiResponse<object>.Fail("La orden no existe.")
            );

        var response = OrderMapper.MapOrderResponse(order);

        return Ok(
            ApiResponse<OrderResponse>.Ok(
                response,
                "Estado de la orden actualizado correctamente."
            )
        );
    }

    [Authorize]
    [HttpPost("UpdatePaymentStatus")]
    public async Task<IActionResult> UpdatePaymentStatus(
    int id,
    UpdatePaymentStatusRequest request,
    CancellationToken ct)
    {
        if (tenantId == null)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                ApiResponse<object>.Fail(
                    "El usuario no tiene un establecimiento asociado."
                ));
        }

        if (id <= 0)
            return BadRequest(
                ApiResponse<object>.Fail("Identificador de orden inválido.")
            );

        if (!Enum.IsDefined(typeof(PaymentStatus), request.PaymentStatus))
            return BadRequest(
                ApiResponse<object>.Fail("Estado de pago inválido.")
            );

        var order = await orderService.UpdatePaymentStatusAsync(
            id,
            request.PaymentStatus,
            tenantId.Value,
            ct
        );

        if (order == null)
            return NotFound(
                ApiResponse<object>.Fail("La orden no existe.")
            );

        var response = OrderMapper.MapOrderResponse(order);

        return Ok(
            ApiResponse<OrderResponse>.Ok(
                response,
                "Estado del pago actualizado correctamente."
            )
        );
    }
}
