using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Enums;
using ShopProject.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Orders.Command.Handlers
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, int>
    {
        private readonly IUnitOfWork _uow;
        private readonly IStockNotificationService _notificationService;
        private readonly ICacheService _cacheService;

        public CreateOrderHandler(
            IUnitOfWork uow, 
            IStockNotificationService notificationService,
            ICacheService cacheService)
        {
            _uow = uow;
            _notificationService = notificationService;
            _cacheService = cacheService;
        }

        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            // 1. Idempotency check: Return existing order if identical key was already submitted
            if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
            {
                var existingOrder = await _uow.Orders.GetQueryable()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.IdempotencyKey == request.IdempotencyKey, cancellationToken);

                if (existingOrder != null)
                {
                    return existingOrder.Id;
                }
            }

            // 2. Validate Customer
            var customer = await _uow.Customers.GetByIdAsync(request.CustomerId, cancellationToken);
            if (customer == null || customer.IsDeleted)
            {
                throw new NotFoundException(nameof(Customer), request.CustomerId);
            }

            // 3. Execute within transactional boundary with concurrency handling
            var updatedProducts = new List<Product>();
            int orderId = 0;

            const int maxConcurrencyRetries = 3;
            for (int retry = 0; retry < maxConcurrencyRetries; retry++)
            {
                try
                {
                    orderId = await _uow.ExecuteInTransactionAsync(async () =>
                    {
                        updatedProducts.Clear();

                        var order = new Order
                        {
                            CustomerId = request.CustomerId,
                            OrderDate = DateTime.UtcNow,
                            Status = OrderStatus.Pending,
                            PaymentStatus = PaymentStatus.Unpaid,
                            IdempotencyKey = request.IdempotencyKey
                        };

                        // Process and deduct items
                        foreach (var itemRequest in request.Items)
                        {
                            var product = await _uow.Products.GetByIdAsync(itemRequest.ProductId, cancellationToken);
                            if (product == null)
                            {
                                throw new NotFoundException(nameof(Product), itemRequest.ProductId);
                            }

                            // Domain method validates stock availability and decrements
                            order.AddItem(product, itemRequest.Quantity);
                            _uow.Products.Update(product);
                            updatedProducts.Add(product);
                        }

                        // Process Discount if provided
                        if (!string.IsNullOrWhiteSpace(request.DiscountCode))
                        {
                            var normalizedCode = request.DiscountCode.Trim().ToUpperInvariant();
                            var discount = await _uow.Discount.GetQueryable()
                                .FirstOrDefaultAsync(d => d.Code.ToUpper() == normalizedCode, cancellationToken);

                            if (discount == null || !discount.IsValid())
                            {
                                throw new BadRequestException($"Discount coupon '{request.DiscountCode}' is invalid, inactive, or expired.");
                            }

                            // Verify customer single-use restriction
                            var hasUsedDiscount = await _uow.CustomerDiscountUsages.GetQueryable()
                                .AnyAsync(u => u.CustomerId == request.CustomerId && u.DiscountId == discount.Id, cancellationToken);

                            if (hasUsedDiscount)
                            {
                                throw new BadRequestException($"Customer has already redeemed discount coupon '{discount.Code}'.");
                            }

                            order.ApplyDiscount(discount);
                            _uow.Discount.Update(discount);

                            var discountUsage = new CustomerDiscountUsage
                            {
                                CustomerId = customer.Id,
                                DiscountId = discount.Id,
                                Order = order,
                                UsedAt = DateTime.UtcNow
                            };
                            await _uow.CustomerDiscountUsages.AddAsync(discountUsage, cancellationToken);
                        }

                        await _uow.Orders.AddAsync(order, cancellationToken);
                        await _uow.CompleteAsync(cancellationToken);

                        return order.Id;
                    }, cancellationToken);

                    // Successfully committed transaction
                    break;
                }
                catch (DbUpdateConcurrencyException) when (retry < maxConcurrencyRetries - 1)
                {
                    // Concurrency conflict occurred on stock or coupon, retry attempt
                    await Task.Delay(50 * (retry + 1), cancellationToken);
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    throw new ConcurrencyConflictException("Another transaction modified the inventory concurrently. Please retry checkout.", ex);
                }
            }

            // Invalidate Product catalog cache
            await _cacheService.RemoveByPrefixAsync("products_", cancellationToken);

            // Broadcast real-time stock updates to clients
            foreach (var prod in updatedProducts)
            {
                await _notificationService.NotifyStockUpdateAsync(prod.Id, prod.Name, prod.Stock, cancellationToken);
            }

            return orderId;
        }
    }
}
