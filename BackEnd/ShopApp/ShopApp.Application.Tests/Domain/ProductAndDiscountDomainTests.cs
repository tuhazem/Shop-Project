using FluentAssertions;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Exceptions;
using System;
using Xunit;

namespace ShopApp.Application.Tests.Domain
{
    public class ProductAndDiscountDomainTests
    {
        [Fact]
        public void DeductStock_Should_ReduceStock_WhenQuantityIsAvailable()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Mouse", Stock = 10 };

            // Act
            product.DeductStock(4);

            // Assert
            product.Stock.Should().Be(6);
        }

        [Fact]
        public void DeductStock_Should_ThrowInsufficientStockException_WhenStockIsInsufficient()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Mouse", Stock = 2 };

            // Act & Assert
            var act = () => product.DeductStock(3);
            act.Should().Throw<InsufficientStockException>()
                .WithMessage("*insufficient stock*");
        }

        [Fact]
        public void RestoreStock_Should_IncreaseStock()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Mouse", Stock = 5 };

            // Act
            product.RestoreStock(5);

            // Assert
            product.Stock.Should().Be(10);
        }

        [Fact]
        public void Discount_CalculateDiscountAmount_Should_CalculateCorrectly()
        {
            // Arrange - 20% discount (0.20 or 20)
            var discount = new Discount
            {
                Code = "SAVE20",
                Percentage = 0.20m,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                Active = true,
                MaxUsageCount = 100,
                CurrentUsageCount = 0
            };

            // Act
            var amount = discount.CalculateDiscountAmount(200m);

            // Assert
            amount.Should().Be(40m); // 20% of 200 = 40
        }

        [Fact]
        public void Discount_IncrementUsage_Should_ThrowBadRequestException_WhenMaxLimitReached()
        {
            // Arrange
            var discount = new Discount
            {
                Code = "ONE_TIME",
                Percentage = 0.50m,
                ExpiryDate = DateTime.UtcNow.AddDays(1),
                Active = true,
                MaxUsageCount = 1,
                CurrentUsageCount = 1 // Already used once
            };

            // Act & Assert
            var act = () => discount.IncrementUsage();
            act.Should().Throw<BadRequestException>()
                .WithMessage("*max usage limit*");
        }
    }
}
