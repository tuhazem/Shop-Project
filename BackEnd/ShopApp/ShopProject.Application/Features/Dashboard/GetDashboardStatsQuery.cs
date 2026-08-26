using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.DTOs;
using ShopProject.Application.Common.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Dashboard
{
    public record GetDashboardStatsQuery : IRequest<DashboardStatsDto>;

    public class GetDashboardStatsHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICacheService _cacheService;

        public GetDashboardStatsHandler(IUnitOfWork uow, ICacheService cacheService)
        {
            _uow = uow;
            _cacheService = cacheService;
        }

        public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
        {
            // Cache dashboard stats with a short TTL (1 minute) for dashboard responsiveness
            return await _cacheService.GetOrCreateAsync("dashboard_stats", async () =>
            {
                var startOfDay = DateTime.UtcNow.Date;

                var totalRevenue = await _uow.Orders.GetQueryable()
                    .AsNoTracking()
                    .Where(o => o.OrderDate >= startOfDay)
                    .SumAsync(o => o.TotalPrice, cancellationToken);

                var totalOrders = await _uow.Orders.GetQueryable()
                    .AsNoTracking()
                    .CountAsync(o => o.OrderDate >= startOfDay, cancellationToken);

                var topSelling = await _uow.Orderitems.GetQueryable()
                    .AsNoTracking()
                    .GroupBy(oi => oi.Product.Name)
                    .Select(g => new TopProductDto
                    {
                        ProductName = g.Key,
                        TimesSold = g.Sum(x => x.Quantity)
                    })
                    .OrderByDescending(x => x.TimesSold)
                    .Take(5)
                    .ToListAsync(cancellationToken);

                var lowStock = await _uow.Products.GetQueryable()
                    .AsNoTracking()
                    .Where(p => p.Stock < 10)
                    .Select(p => new LowStockProductDto
                    {
                        ProductId = p.Id,
                        ProductName = p.Name,
                        CurrentStock = p.Stock
                    })
                    .OrderBy(p => p.CurrentStock)
                    .ToListAsync(cancellationToken);

                return new DashboardStatsDto
                {
                    TotalRevenueToday = totalRevenue,
                    TotalOrderToday = totalOrders,
                    TopSellingProducts = topSelling,
                    LowStockAlert = lowStock
                };
            }, expiration: TimeSpan.FromMinutes(1), cancellationToken: cancellationToken);
        }
    }
}
