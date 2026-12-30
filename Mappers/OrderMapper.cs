using DrinksOrdering.DTOs.Responses.Order;
using DrinksOrdering.Models;

namespace DrinksOrdering.Mappers
{
    public static class OrderMapper
    {
        public static OrderResponse MapOrderResponse(Order order)
        {
            return new OrderResponse
            {
                Id = order.Id,
                PublicId = order.PublicId,
                CustomerSessionId = order.CustomerSessionId,
                CreatedAtUtc = DateTime.UtcNow,
                OrderStatus = order.OrderStatus,
                PaymentStatus = order.PaymentStatus,
                Total = order.Total,
                Notes = order.Notes,
                

                Details = order.Details.Select(d => new OrderDetailResponse
                {
                    ProductId = d.ProductId,
                    ProductName = d.ProductName,
                    UnitPrice = d.UnitPrice,
                    Quantity = d.Quantity,
                    LineTotal = d.LineTotal,

                    Options = d.Options.Select(o => new OrderDetailOptionResponse
                    {
                        Name = o.Name,
                        ExtraPrice = o.ExtraPrice
                    }).ToList()
                }).ToList()
            };
        }
    }
}
