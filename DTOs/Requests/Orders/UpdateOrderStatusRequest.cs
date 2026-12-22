using DrinksOrdering.Enums;

namespace DrinksOrdering.DTOs.Requests.Orders
{
    public class UpdateOrderStatusRequest
    {
        public OrderStatus Status { get; set; }
    }
}
