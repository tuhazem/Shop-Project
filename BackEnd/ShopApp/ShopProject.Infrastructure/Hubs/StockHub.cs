using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace ShopProject.Infrastructure.Hubs
{
    public class StockHub : Hub<IStockHubClient>
    {
        public async Task JoinProductGroup(int productId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Product_{productId}");
        }

        public async Task LeaveProductGroup(int productId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Product_{productId}");
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}
