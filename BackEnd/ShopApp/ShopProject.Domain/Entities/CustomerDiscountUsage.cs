using System;

namespace ShopProject.Domain.Entities
{
    public class CustomerDiscountUsage
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int DiscountId { get; set; }
        public Discount Discount { get; set; } = null!;

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public DateTime UsedAt { get; set; } = DateTime.UtcNow;
    }
}
