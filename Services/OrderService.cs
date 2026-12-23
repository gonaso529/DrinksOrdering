using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Requests.Orders;
using DrinksOrdering.DTOs.Requests.Paging;
using DrinksOrdering.DTOs.Responses.Order;
using DrinksOrdering.Enums;
using DrinksOrdering.Models;
using DrinksOrdering.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Services;

public class OrderService: IOrderService
{
    private readonly AppDbContext db;

    public OrderService(AppDbContext db)
    {
        this.db = db;
    }
    public async Task<CreateOrderResult> CreateAsync(
    CreateOrderRequest request, int? tenantId,
    CancellationToken ct)
    {
        if (request.ClientRequestId == Guid.Empty)
            throw new ArgumentException("ClientRequestId es obligatorio.");

        if (request.Items == null || request.Items.Count == 0)
            throw new ArgumentException("El pedido debe contener al menos un producto.");

        var session = await db.CustomerSessions
            .SingleOrDefaultAsync(
                x => x.Token == request.SessionToken && x.IsActive,
                ct)
            ?? throw new KeyNotFoundException(
                "La sesión no existe o está inactiva.");

        // 1. Verificar si ya existe el pedido
        var existingOrder = await db.Orders
            .Include(o => o.Details)
            .FirstOrDefaultAsync(
                o => o.CustomerSessionId == session.Id &&
                     o.ClientRequestId == request.ClientRequestId && o.EstablishmentId == tenantId,
                ct);

        if (existingOrder != null)
        {
            return new CreateOrderResult
            {
                Order = existingOrder,
                AlreadyExists = true,
                Message = "Ya existe un pedido realizado con esta solicitud."
            };
        }

        // 2. Crear nuevo pedido
        var order = new Order
        {
            CustomerSessionId = session.Id,
            ClientRequestId = request.ClientRequestId,
            OrderStatus = OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow,
            EstablishmentId = tenantId.Value
        };

        foreach (var item in request.Items)
        {
            if (item.Quantity < 1 || item.Quantity > 50)
                throw new ArgumentException(
                    "La cantidad debe estar entre 1 y 50.");

            var product = await db.Products
                .SingleOrDefaultAsync(
                    p => p.Id == item.ProductId && p.IsAvailable && p.EstablishmentId == tenantId,
                    ct)
                ?? throw new KeyNotFoundException(
                    $"El producto {item.ProductId} no está disponible.");

            var unitPrice = product.Price;

            var detail = new OrderDetail
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = unitPrice,
                Quantity = item.Quantity,
                LineTotal = unitPrice * item.Quantity
            };

            order.Details.Add(detail);
        }

        // 3. Calcular total
        order.Total = order.Details.Sum(x => x.LineTotal);

        session.LastActivityAtUtc = DateTime.UtcNow;

        // 4. Guardar pedido
        db.Orders.Add(order);

        await db.SaveChangesAsync(ct);

        // 5. Devolver resultado
        return new CreateOrderResult
        {
            Order = order,
            AlreadyExists = false,
            Message = "¡Pedido creado correctamente!"
        };
    }

    public async Task<PagedResult<Order>> GetAllOrderAsync(GetOrdersQuery query, int tenantId, CancellationToken ct)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var ordersQuery = db.Orders
            .AsNoTracking()
            .AsQueryable().Where(o => o.EstablishmentId == tenantId);

        // Filtro por estado de orden (Enum)
        if (query.OrderStatus.HasValue)
        {
            if (!Enum.IsDefined(typeof(OrderStatus), query.OrderStatus.Value))
            {
                throw new ArgumentException("Estado de orden inválido.");
            }

            var status = (OrderStatus)query.OrderStatus.Value;

            ordersQuery = ordersQuery.Where(
                o => o.OrderStatus == status
            );
        }

        // Filtro por estado de pago (Enum)
        if (query.PaymentStatus.HasValue)
        {
            if (!Enum.IsDefined(typeof(PaymentStatus), query.PaymentStatus.Value))
            {
                throw new ArgumentException("Estado de pago inválido.");
            }

            var status = (PaymentStatus)query.PaymentStatus.Value;

            ordersQuery = ordersQuery.Where(
                o => o.PaymentStatus == status
            );
        }

        // Filtro por fecha inicial
        if (query.FromUtc.HasValue)
        {
            ordersQuery = ordersQuery.Where(
                o => o.CreatedAtUtc >= query.FromUtc.Value
            );
        }

        // Filtro por fecha final
        if (query.ToUtc.HasValue)
        {
            ordersQuery = ordersQuery.Where(
                o => o.CreatedAtUtc <= query.ToUtc.Value
            );
        }

        // Contar resultados
        var totalCount = await ordersQuery.CountAsync(ct);

        // Obtener página solicitada
        var items = await ordersQuery
            .OrderByDescending(o => o.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(o => o.Details)
                .ThenInclude(d => d.Options)
            .ToListAsync(ct);

        return new PagedResult<Order>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(
                totalCount / (double)pageSize
            )
        };
    }

    public async Task<Order?> GetOrderByIdAsync(int id, int tenantId, CancellationToken ct)
    {
        return await db.Orders
            .AsNoTracking()
            .Include(o => o.Details)
                .ThenInclude(d => d.Options)
            .FirstOrDefaultAsync(o => o.Id == id && o.EstablishmentId == tenantId, ct);
    }

    public async Task<Order?> UpdateStatusAsync(int id, OrderStatus status, int tenantId, CancellationToken ct)
    {
        var order = await db.Orders
            .Include(o => o.Details)
                .ThenInclude(d => d.Options)
            .FirstOrDefaultAsync(o => o.Id == id && o.EstablishmentId == tenantId , ct);

        if (order == null)
            return null;

        order.OrderStatus = status;

        await db.SaveChangesAsync(ct);

        return order;
    }

    public async Task<Order?> UpdatePaymentStatusAsync(int id, PaymentStatus paymentStatus, int tenantId, CancellationToken ct)
    {
        var order = await db.Orders
            .Include(o => o.Details)
                .ThenInclude(d => d.Options)
            .FirstOrDefaultAsync(o => o.Id == id && o.EstablishmentId == tenantId, ct);

        if (order == null)
            return null;

        order.PaymentStatus = paymentStatus;

        await db.SaveChangesAsync(ct);

        return order;
    }

    public async Task<Order?> GetOrderByPublicIdAsync(Guid publicId, Guid sessionToken, CancellationToken ct)
    {
        return await db.Orders
            .Include(o => o.CustomerSession)
            .Include(o => o.Details)
                .ThenInclude(d => d.Options)
            .FirstOrDefaultAsync(
                o => o.PublicId == publicId &&
                     o.CustomerSession != null &&
                     o.CustomerSession.Token == sessionToken,
                ct
            );
    }
}
