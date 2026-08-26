using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Discount> Discounts => Set<Discount>();
        public DbSet<CustomerDiscountUsage> CustomerDiscountUsages => Set<CustomerDiscountUsage>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Soft delete query filter for Customer
            builder.Entity<Customer>().HasQueryFilter(c => !c.IsDeleted);

            // Customer unique indexes & decimals
            builder.Entity<Customer>()
                .HasIndex(c => c.Phone)
                .IsUnique();

            builder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique()
                .HasFilter("[Email] IS NOT NULL");

            builder.Entity<Customer>()
                .Property(c => c.Balance)
                .HasColumnType("decimal(18,2)");

            // Product concurrency token & configuration
            builder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price)
                    .HasColumnType("decimal(18,2)");

                entity.Property(p => p.RowVersion)
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.HasIndex(p => p.Barcode)
                    .IsUnique()
                    .HasFilter("[Barcode] IS NOT NULL AND [Barcode] <> ''");
            });

            // Discount configuration
            builder.Entity<Discount>(entity =>
            {
                entity.Property(d => d.Percentage)
                    .HasColumnType("decimal(18,4)");

                entity.Property(d => d.RowVersion)
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.HasIndex(d => d.Code)
                    .IsUnique();
            });

            // Order configuration
            builder.Entity<Order>(entity =>
            {
                entity.Property(o => o.TotalPrice)
                    .HasColumnType("decimal(18,2)");

                entity.Property(o => o.DiscountAmount)
                    .HasColumnType("decimal(18,2)");

                entity.HasIndex(o => o.IdempotencyKey)
                    .IsUnique()
                    .HasFilter("[IdempotencyKey] IS NOT NULL");

                entity.HasOne(o => o.Customer)
                    .WithMany()
                    .HasForeignKey(o => o.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Discount)
                    .WithMany()
                    .HasForeignKey(o => o.DiscountId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // OrderItem configuration
            builder.Entity<OrderItem>(entity =>
            {
                entity.Property(oi => oi.UnitPrice)
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(oi => oi.Product)
                    .WithMany()
                    .HasForeignKey(oi => oi.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(oi => oi.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // CustomerDiscountUsage configuration
            builder.Entity<CustomerDiscountUsage>(entity =>
            {
                entity.HasIndex(u => new { u.CustomerId, u.DiscountId })
                    .IsUnique();

                entity.HasOne(u => u.Customer)
                    .WithMany()
                    .HasForeignKey(u => u.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.Discount)
                    .WithMany()
                    .HasForeignKey(u => u.DiscountId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.Order)
                    .WithMany()
                    .HasForeignKey(u => u.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // RefreshToken configuration
            builder.Entity<RefreshToken>(entity =>
            {
                entity.HasOne(r => r.User)
                    .WithMany(u => u.RefreshTokens)
                    .HasForeignKey(r => r.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
