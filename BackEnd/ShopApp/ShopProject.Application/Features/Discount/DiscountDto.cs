using System;

namespace ShopProject.Application.Features.Discount
{
    public class DiscountDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public int MaxUsageCount { get; set; }
        public int CurrentUsageCount { get; set; }
    }
}
