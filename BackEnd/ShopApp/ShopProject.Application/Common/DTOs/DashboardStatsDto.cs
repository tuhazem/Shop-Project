using System.Collections.Generic;

namespace ShopProject.Application.Common.DTOs
{
    public class DashboardStatsDto
    {
        public decimal TotalRevenueToday { get; set; }
        public decimal TotalSalaryToday { get => TotalRevenueToday; set => TotalRevenueToday = value; }
        public int TotalOrderToday { get; set; }
        public List<TopProductDto> TopSellingProducts { get; set; } = new();
        public List<LowStockProductDto> LowStockAlert { get; set; } = new();
    }

    public class TopProductDto
    {
        public string ProductName { get; set; } = string.Empty;
        public int TimesSold { get; set; }
    }

    public class LowStockProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
    }
}
