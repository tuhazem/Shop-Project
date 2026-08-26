using ShopProject.Domain.Exceptions;
using System;
using System.ComponentModel.DataAnnotations;

namespace ShopProject.Domain.Entities
{
    public class Discount
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public decimal Percentage { get; set; } // e.g. 0.15 for 15% or normalized in setter
        public DateTime ExpiryDate { get; set; }
        public bool Active { get; set; } = true;

        public int MaxUsageCount { get; set; } = int.MaxValue;
        public int CurrentUsageCount { get; set; } = 0;

        [Timestamp]
        public byte[] RowVersion { get; set; } = [];

        public bool IsValid()
        {
            return Active && ExpiryDate >= DateTime.UtcNow && CurrentUsageCount < MaxUsageCount;
        }

        public decimal CalculateDiscountAmount(decimal totalAmount)
        {
            if (!IsValid() || totalAmount <= 0)
                return 0;

            // Handle percentage whether represented as 0.15 or 15
            decimal rate = Percentage > 1 ? Percentage / 100m : Percentage;
            if (rate > 1) rate = 1;
            if (rate < 0) rate = 0;

            return Math.Round(totalAmount * rate, 2);
        }

        public void IncrementUsage()
        {
            if (!IsValid())
                throw new BadRequestException($"Discount coupon '{Code}' is invalid, expired, or has reached max usage limit.");

            CurrentUsageCount++;
        }
    }
}
