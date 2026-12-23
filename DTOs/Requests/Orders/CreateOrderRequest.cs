namespace DrinksOrdering.DTOs.Requests.Orders
{
    public class CreateOrderRequest
    {
        public int EstablishmentId { get; set; }
        public Guid SessionToken { get; set; }
        public Guid? ClientRequestId { get; set; }
        public string? Notes { get; set; }
        public List<CreateOrderItemRequest> Items { get; set; } = new();
    }
}
