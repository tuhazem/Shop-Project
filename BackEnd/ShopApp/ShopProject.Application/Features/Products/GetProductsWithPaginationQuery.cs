using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Common.Models;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Products
{
    public record GetProductsWithPaginationQuery : IRequest<PagedResult<ProductDTO>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? InStockOnly { get; set; }
        public string? SortBy { get; set; } // "name", "price", "stock", "id"
        public bool SortDescending { get; set; } = false;
    }

    public class GetProductsWithPaginationQueryHandler : IRequestHandler<GetProductsWithPaginationQuery, PagedResult<ProductDTO>>
    {
        private readonly IApplicationDbContext _context;

        public GetProductsWithPaginationQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<ProductDTO>> Handle(GetProductsWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            // 1. Search filter
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();
                query = query.Where(p => p.Name.Contains(term) || p.Description.Contains(term) || p.Barcode.Contains(term));
            }

            // 2. Category filter
            if (request.CategoryId.HasValue && request.CategoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == request.CategoryId.Value);
            }

            // 3. Price range filters
            if (request.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= request.MaxPrice.Value);
            }

            // 4. In-stock filter
            if (request.InStockOnly.HasValue && request.InStockOnly.Value)
            {
                query = query.Where(p => p.Stock > 0);
            }

            // 5. Dynamic Sorting
            query = (request.SortBy?.ToLowerInvariant(), request.SortDescending) switch
            {
                ("price", false) => query.OrderBy(p => p.Price),
                ("price", true) => query.OrderByDescending(p => p.Price),
                ("name", false) => query.OrderBy(p => p.Name),
                ("name", true) => query.OrderByDescending(p => p.Name),
                ("stock", false) => query.OrderBy(p => p.Stock),
                ("stock", true) => query.OrderByDescending(p => p.Stock),
                ("id", true) => query.OrderByDescending(p => p.Id),
                _ => query.OrderBy(p => p.Id)
            };

            // 6. Direct projection into DTO for database optimization
            var projectedQuery = query.Select(p => new ProductDTO(
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.CategoryId,
                p.Category != null ? p.Category.Name : string.Empty,
                p.Stock,
                p.Barcode
            ));

            return await PagedResult<ProductDTO>.CreateAsync(projectedQuery, request.PageNumber, request.PageSize, cancellationToken);
        }
    }
}
