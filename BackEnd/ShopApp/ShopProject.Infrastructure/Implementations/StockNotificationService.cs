using Microsoft.AspNetCore.SignalR;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Infrastructure.Hubs;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Infrastructure.Implementations
{
    public class StockNotificationService : IStockNotificationService
    {
        private readonly IHubContext<StockHub, IStockHubClient> _hubContext;

        public StockNotificationService(IHubContext<StockHub, IStockHubClient> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyStockUpdateAsync(int productId, string productName, int newStock, CancellationToken cancellationToken = default)
        {
            // Send both to general subscribers and specific product group
            await _hubContext.Clients.All.ReceiveStockUpdate(productId, productName, newStock);
            await _hubContext.Clients.Group($"Product_{productId}").ReceiveStockUpdate(productId, productName, newStock);
        }
    }
}
