using DrinksOrdering.Enums;

namespace DrinksOrdering.DTOs;

public record CreateSessionResponse(Guid SessionToken);
//public record CreateOrderRequest(Guid SessionToken, List<CreateOrderItemRequest> Items);
//public record CreateOrderItemRequest(int ProductId, int Quantity, List<int> OptionIds);
//public record UpdateOrderStatusRequest(OrderStatus Status);
//public record CreateProductRequest(int CategoryId, string Name, string? Description, string? ImageUrl, decimal Price, bool IsAvailable = true);
