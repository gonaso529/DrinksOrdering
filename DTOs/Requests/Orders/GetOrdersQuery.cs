namespace DrinksOrdering.DTOs.Requests.Orders
{
    public class GetOrdersQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int? OrderStatus { get; set; }
        public int? PaymentStatus { get; set; }
        public DateTime? FromUtc { get; set; }
        public DateTime? ToUtc { get; set; }
    }
}
