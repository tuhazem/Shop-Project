using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common.Models;
using ShopProject.Application.Features.Orders;
using ShopProject.Application.Features.Orders.Command;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShopProject.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<Result<int>>> CreateOrder(
            [FromBody] CreateOrderCommand createOrder,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKeyHeader = null)
        {
            if (string.IsNullOrWhiteSpace(createOrder.IdempotencyKey) && !string.IsNullOrWhiteSpace(idempotencyKeyHeader))
            {
                createOrder.IdempotencyKey = idempotencyKeyHeader;
            }

            var orderId = await _mediator.Send(createOrder);
            return Ok(Result<int>.Success(orderId, "Order created successfully.", 201));
        }

        [HttpGet("all")]
        public async Task<ActionResult<Result<IEnumerable<OrderDto>>>> GetAllOrders()
        {
            var orders = await _mediator.Send(new GetAllOrderQuery());
            return Ok(Result<IEnumerable<OrderDto>>.Success(orders));
        }

        [HttpGet]
        public async Task<ActionResult<Result<PagedResult<OrderDto>>>> GetPagedOrders([FromQuery] GetOrdersWithPaginationQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(Result<PagedResult<OrderDto>>.Success(result));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Result<OrderDto>>> GetOrderById(int id)
        {
            var order = await _mediator.Send(new GetOrderByIdQuery(id));
            return Ok(Result<OrderDto>.Success(order));
        }
    }
}
