namespace DrinksOrdering.Enums
{
    public enum OrderStatus
    {
        Pending = 1,
        Confirmed = 2,
        Preparing = 3,
        Ready = 4,
        Delivered = 5,
        Cancelled = 6
    }

    public enum PaymentStatus
    {
        Pending = 1,
        Paid = 2,
        Failed = 3,
        Refunded = 4
    }

    public enum UserRole
    {
        Admin = 1,
        Employee = 2,
        Kitchen = 3
    }
}
