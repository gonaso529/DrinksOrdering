using DrinksOrdering.Enums;
using DrinksOrdering.Models;

namespace DrinksOrdering.DTOs.Responses.Order
{
    public class OrderResponse
    {
        public Guid PublicId { get; set; }
        public int Id { get; set; }

        public int CustomerSessionId { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public OrderStatus OrderStatus { get; set; }

        public PaymentStatus PaymentStatus { get; set; }

        public decimal Total { get; set; }

        public List<OrderDetailResponse> Details { get; set; } = new();
        public string? Notes { get; set; }
    }

    public class OrderDetailResponse
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public decimal LineTotal { get; set; }

        public List<OrderDetailOptionResponse> Options { get; set; } = new();
    }

    public class OrderDetailOptionResponse
    {
        public string Name { get; set; } = string.Empty;

        public decimal ExtraPrice { get; set; }
    }

    public class CreateOrderResult
    {
        public DrinksOrdering.Models.Order Order { get; set; } = null!;

        public bool AlreadyExists { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
