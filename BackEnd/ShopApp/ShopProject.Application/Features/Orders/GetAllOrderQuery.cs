using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Common.Models;
using ShopProject.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Orders
{
    public record GetAllOrderQuery : IRequest<IEnumerable<OrderDto>>;

    public record GetOrdersWithPaginationQuery : IRequest<PagedResult<OrderDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? CustomerId { get; set; }
        public OrderStatus? Status { get; set; }
    }

    public class GetAllOrderQueryHandler : 
        IRequestHandler<GetAllOrderQuery, IEnumerable<OrderDto>>,
        IRequestHandler<GetOrdersWithPaginationQuery, PagedResult<OrderDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetAllOrderQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<OrderDto>> Handle(GetAllOrderQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Orders.GetQueryable()
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.Discount)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate);

            return await query.Select(o => new OrderDto
            {
                Id = o.Id,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer.Name,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalPrice,
                DiscountAmount = o.DiscountAmount,
                Status = o.Status,
                PaymentStatus = o.PaymentStatus,
                DiscountCode = o.Discount != null ? o.Discount.Code : null,
                IdempotencyKey = o.IdempotencyKey,
                Items = o.OrderItems.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
            }).ToListAsync(cancellationToken);
        }

        public async Task<PagedResult<OrderDto>> Handle(GetOrdersWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Orders.GetQueryable()
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.Discount)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .AsQueryable();

            if (request.CustomerId.HasValue)
            {
                query = query.Where(o => o.CustomerId == request.CustomerId.Value);
            }

            if (request.Status.HasValue)
            {
                query = query.Where(o => o.Status == request.Status.Value);
            }

            query = query.OrderByDescending(o => o.OrderDate);

            var projectedQuery = query.Select(o => new OrderDto
            {
                Id = o.Id,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer.Name,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalPrice,
                DiscountAmount = o.DiscountAmount,
                Status = o.Status,
                PaymentStatus = o.PaymentStatus,
                DiscountCode = o.Discount != null ? o.Discount.Code : null,
                IdempotencyKey = o.IdempotencyKey,
                Items = o.OrderItems.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
            });

            return await PagedResult<OrderDto>.CreateAsync(projectedQuery, request.PageIndex, request.PageSize, cancellationToken);
        }
    }
}
