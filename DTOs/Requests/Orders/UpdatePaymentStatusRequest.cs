using DrinksOrdering.Enums;

namespace DrinksOrdering.DTOs.Requests.Orders
{
    public class UpdatePaymentStatusRequest
    {
        public PaymentStatus PaymentStatus { get; set; }
    }
}
