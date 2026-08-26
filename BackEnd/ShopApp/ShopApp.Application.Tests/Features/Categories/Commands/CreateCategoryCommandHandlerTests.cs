using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Features.Categories.Commands;
using ShopProject.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace ShopApp.Application.Tests.Features.Categories.Commands
{
    public class CreateCategoryCommandHandlerTests
    {
        private readonly Mock<IApplicationDbContext> _contextMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly CreateCategoryCommandHandler _handler;

        public CreateCategoryCommandHandlerTests()
        {
            _contextMock = new Mock<IApplicationDbContext>();
            _cacheServiceMock = new Mock<ICacheService>();
            _handler = new CreateCategoryCommandHandler(_contextMock.Object, _cacheServiceMock.Object);
        }

        [Fact]
        public async Task Handle_Should_AddCategoryAndReturnId()
        {
            // Arrange
            var command = new CreateCategoryCommand { Name = "Test Category" };
            var categories = new List<Category>();
            var mockSet = CreateMockDbSet(categories);

            _contextMock.Setup(c => c.Categories).Returns(mockSet.Object);
            _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            _contextMock.Verify(c => c.Categories.AddAsync(It.Is<Category>(cat => cat.Name == command.Name), It.IsAny<CancellationToken>()), Times.Once);
            _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _cacheServiceMock.Verify(c => c.RemoveAsync("categories_all", It.IsAny<CancellationToken>()), Times.Once);
            result.Should().Be(0); 
        }

        private static Mock<DbSet<T>> CreateMockDbSet<T>(List<T> sourceList) where T : class
        {
            var queryable = sourceList.AsQueryable();
            var mockSet = new Mock<DbSet<T>>();
            mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());
            mockSet.Setup(d => d.AddAsync(It.IsAny<T>(), It.IsAny<CancellationToken>()))
                .Callback<T, CancellationToken>((entity, _) => sourceList.Add(entity))
                .ReturnsAsync((T entity, CancellationToken _) => null!);
            return mockSet;
        }
    }
}
