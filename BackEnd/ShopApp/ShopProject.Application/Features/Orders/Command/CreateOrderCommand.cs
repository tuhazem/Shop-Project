using MediatR;
using System.Collections.Generic;

namespace ShopProject.Application.Features.Orders.Command
{
    public class CreateOrderCommand : IRequest<int>
    {
        public int CustomerId { get; set; }
        public List<OrderItemRequest> Items { get; set; } = new();
        public string? DiscountCode { get; set; }
        public string? IdempotencyKey { get; set; }
    }

    public class OrderItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
