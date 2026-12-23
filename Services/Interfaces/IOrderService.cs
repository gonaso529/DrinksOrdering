using DrinksOrdering.DTOs.Responses.Order;
using DrinksOrdering.Enums;
using DrinksOrdering.Models;
using DrinksOrdering.DTOs.Requests.Orders;
using DrinksOrdering.DTOs.Requests.Paging;

namespace DrinksOrdering.Services.Interfaces
{
    public interface IOrderService
    {
        Task<CreateOrderResult> CreateAsync(CreateOrderRequest request, int? tenantId, CancellationToken ct);
        Task<PagedResult<Order>> GetAllOrderAsync(GetOrdersQuery query, int tenantId, CancellationToken ct);
        Task<Order?> GetOrderByIdAsync(int id, int tenantId, CancellationToken ct);
        Task<Order?> UpdateStatusAsync(int id, OrderStatus status, int tenantId, CancellationToken ct);
        Task<Order?> UpdatePaymentStatusAsync(int id, PaymentStatus paymentStatus, int tenantId, CancellationToken ct);
        Task<Order?> GetOrderByPublicIdAsync(Guid publicId, Guid sessionToken,CancellationToken ct);
    }
}
