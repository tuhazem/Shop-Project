using ShopProject.Domain.Enums;
using ShopProject.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShopProject.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DiscountAmount { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        public string? IdempotencyKey { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public int? DiscountId { get; set; }
        public Discount? Discount { get; set; }

        public void AddItem(Product product, int quantity)
        {
            if (product == null)
                throw new BadRequestException("Cannot add a null product to the order.");

            if (quantity <= 0)
                throw new BadRequestException("Quantity must be greater than zero.");

            // Deduct stock atomically / through product invariant
            product.DeductStock(quantity);

            var existingItem = OrderItems.FirstOrDefault(i => i.ProductId == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = quantity,
                    UnitPrice = product.Price,
                    OrderId = Id,
                    Order = this
                });
            }

            RecalculateTotals();
        }

        public void ApplyDiscount(Discount discount)
        {
            if (discount == null) return;

            discount.IncrementUsage();
            DiscountId = discount.Id;
            Discount = discount;
            RecalculateTotals();
        }

        public void RecalculateTotals()
        {
            decimal grossTotal = OrderItems.Sum(item => item.Quantity * item.UnitPrice);
            if (Discount != null)
            {
                DiscountAmount = Discount.CalculateDiscountAmount(grossTotal);
            }
            else
            {
                DiscountAmount = 0;
            }

            TotalPrice = Math.Max(0, grossTotal - DiscountAmount);
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsPaid()
        {
            PaymentStatus = PaymentStatus.Paid;
            Status = OrderStatus.Confirmed;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Completed)
                throw new BadRequestException("Cannot cancel an order that has already been completed.");

            Status = OrderStatus.Cancelled;
            PaymentStatus = PaymentStatus.Refunded;
            UpdatedAt = DateTime.UtcNow;

            // Restore product stocks
            foreach (var item in OrderItems)
            {
                if (item.Product != null)
                {
                    item.Product.RestoreStock(item.Quantity);
                }
            }
        }
    }
}
