using ShopProject.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Common.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Customer> Customers { get; }
        IGenericRepository<Order> Orders { get; }
        IGenericRepository<Product> Products { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<OrderItem> Orderitems { get; }
        IGenericRepository<Discount> Discount { get; }
        IGenericRepository<CustomerDiscountUsage> CustomerDiscountUsages { get; }
        IGenericRepository<RefreshToken> RefreshTokens { get; }

        Task<int> CompleteAsync(CancellationToken cancellationToken = default);

        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
        Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> action, CancellationToken cancellationToken = default);
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);
    }
}
