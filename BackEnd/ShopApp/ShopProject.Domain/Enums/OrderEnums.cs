namespace ShopProject.Domain.Enums
{
    public enum OrderStatus
    {
        Pending = 1,
        Confirmed = 2,
        Processing = 3,
        Shipped = 4,
        Completed = 5,
        Cancelled = 6
    }

    public enum PaymentStatus
    {
        Unpaid = 1,
        Paid = 2,
        Failed = 3,
        Refunded = 4
    }
}
