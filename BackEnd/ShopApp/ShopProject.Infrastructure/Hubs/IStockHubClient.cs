using System.Threading.Tasks;

namespace ShopProject.Infrastructure.Hubs
{
    public interface IStockHubClient
    {
        Task ReceiveStockUpdate(int productId, string productName, int newStock);
        Task ReceiveOrderNotification(int orderId, string status, decimal totalAmount);
    }
}
