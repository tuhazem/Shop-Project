using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ShopProject.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Product> Products { get; }
        DbSet<Category> Categories { get; }
        DbSet<Customer> Customers { get; }
        DbSet<Order> Orders { get; }
        DbSet<OrderItem> OrderItems { get; }
        DbSet<Discount> Discounts { get; }
        DbSet<CustomerDiscountUsage> CustomerDiscountUsages { get; }
        DbSet<RefreshToken> RefreshTokens { get; }

        DatabaseFacade Database { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
