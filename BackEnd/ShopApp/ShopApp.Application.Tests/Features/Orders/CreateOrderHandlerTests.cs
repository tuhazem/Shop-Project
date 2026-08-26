using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Features.Orders.Command;
using ShopProject.Application.Features.Orders.Command.Handlers;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace ShopApp.Application.Tests.Features.Orders
{
    public class CreateOrderHandlerTests
    {
        private readonly Mock<IUnitOfWork> _uowMock;
        private readonly Mock<IStockNotificationService> _stockNotificationMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly Mock<IGenericRepository<Customer>> _customerRepoMock;
        private readonly Mock<IGenericRepository<Product>> _productRepoMock;
        private readonly Mock<IGenericRepository<Order>> _orderRepoMock;
        private readonly Mock<IGenericRepository<Discount>> _discountRepoMock;
        private readonly Mock<IGenericRepository<CustomerDiscountUsage>> _discountUsageRepoMock;
        private readonly CreateOrderHandler _handler;

        public CreateOrderHandlerTests()
        {
            _uowMock = new Mock<IUnitOfWork>();
            _stockNotificationMock = new Mock<IStockNotificationService>();
            _cacheServiceMock = new Mock<ICacheService>();

            _customerRepoMock = new Mock<IGenericRepository<Customer>>();
            _productRepoMock = new Mock<IGenericRepository<Product>>();
            _orderRepoMock = new Mock<IGenericRepository<Order>>();
            _discountRepoMock = new Mock<IGenericRepository<Discount>>();
            _discountUsageRepoMock = new Mock<IGenericRepository<CustomerDiscountUsage>>();

            _uowMock.Setup(u => u.Customers).Returns(_customerRepoMock.Object);
            _uowMock.Setup(u => u.Products).Returns(_productRepoMock.Object);
            _uowMock.Setup(u => u.Orders).Returns(_orderRepoMock.Object);
            _uowMock.Setup(u => u.Discount).Returns(_discountRepoMock.Object);
            _uowMock.Setup(u => u.CustomerDiscountUsages).Returns(_discountUsageRepoMock.Object);

            // Execute transaction by directly invoking the passed callback
            _uowMock.Setup(u => u.ExecuteInTransactionAsync(It.IsAny<Func<Task<int>>>(), It.IsAny<CancellationToken>()))
                .Returns<Func<Task<int>>, CancellationToken>((action, _) => action());

            _handler = new CreateOrderHandler(_uowMock.Object, _stockNotificationMock.Object, _cacheServiceMock.Object);
        }

        [Fact]
        public async Task Handle_Should_SuccessfullyCreateOrder_AndDeductStock()
        {
            // Arrange
            var customer = new Customer { Id = 1, Name = "Alice", IsDeleted = false };
            var product = new Product { Id = 10, Name = "Laptop", Price = 1500m, Stock = 5 };

            _customerRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
            _productRepoMock.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(product);

            var orders = new List<Order>().AsQueryable();
            _orderRepoMock.Setup(r => r.GetQueryable()).Returns(orders);

            var command = new CreateOrderCommand
            {
                CustomerId = 1,
                Items = new List<OrderItemRequest>
                {
                    new() { ProductId = 10, Quantity = 2 }
                }
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            product.Stock.Should().Be(3); // 5 - 2 = 3
            _orderRepoMock.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
            _stockNotificationMock.Verify(n => n.NotifyStockUpdateAsync(10, "Laptop", 3, It.IsAny<CancellationToken>()), Times.Once);
            _cacheServiceMock.Verify(c => c.RemoveByPrefixAsync("products_", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_ThrowInsufficientStockException_WhenQuantityExceedsStock()
        {
            // Arrange
            var customer = new Customer { Id = 1, Name = "Alice", IsDeleted = false };
            var product = new Product { Id = 10, Name = "Laptop", Price = 1500m, Stock = 1 };

            _customerRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
            _productRepoMock.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(product);

            var orders = new List<Order>().AsQueryable();
            _orderRepoMock.Setup(r => r.GetQueryable()).Returns(orders);

            var command = new CreateOrderCommand
            {
                CustomerId = 1,
                Items = new List<OrderItemRequest>
                {
                    new() { ProductId = 10, Quantity = 5 } // 5 > 1
                }
            };

            // Act & Assert
            await Assert.ThrowsAsync<InsufficientStockException>(() => _handler.Handle(command, CancellationToken.None));
            product.Stock.Should().Be(1); // Stock remains unchanged
        }

        [Fact]
        public async Task Handle_Should_ThrowNotFoundException_WhenCustomerDoesNotExist()
        {
            // Arrange
            _customerRepoMock.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Customer)null!);

            var orders = new List<Order>().AsQueryable();
            _orderRepoMock.Setup(r => r.GetQueryable()).Returns(orders);

            var command = new CreateOrderCommand
            {
                CustomerId = 999,
                Items = new List<OrderItemRequest> { new() { ProductId = 10, Quantity = 1 } }
            };

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));
        }
    }
}
