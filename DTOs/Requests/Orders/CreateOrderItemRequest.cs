namespace DrinksOrdering.DTOs.Requests.Orders
{
    public class CreateOrderItemRequest
    {
       public int ProductId { get; set; }
       public int Quantity { get; set; }
       public List<int> OptionIds { get; set; } = new();
    }
}
